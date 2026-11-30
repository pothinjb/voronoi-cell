using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VoronoiCell.Core;

namespace VoronoiCell.Viewer
{
    /// <summary>
    /// Main window: the cell of a site among n sites, restricted to an area of study R. The sites are generated (sample,
    /// antennas, towns, regular network, worst case) or placed with the mouse; the zone served by the selected site is
    /// drawn with its area and its population, the loop can be replayed site by site, and the cost of the algorithm can
    /// be measured for growing n.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>Beyond this number of sites, the whole diagram (n cells, O(n² log n)) is not computed.</summary>
        private const int DiagramLimit = 2000;

        /// <summary>Beyond this number of sites, the iterations are not recorded for the step mode.</summary>
        private const int StepLimit = 5000;

        /// <summary>Number of inhabitants of the territory.</summary>
        private const int PopulationSize = 20000;

        /// <summary>Largest number of iterations listed in the results box in step mode.</summary>
        private const int MaxListedSteps = 300;

        private const int SampleScenario = 0;
        private const int CircleScenario = 4;

        private static readonly string[] ScenarioNames =
        {
            "Sample (8 sites)",
            "Antennas spread uniformly (km)",
            "Antennas around towns (km)",
            "Regular network (jittered grid, km)",
            "Site surrounded on a circle (worst case)",
        };

        private static readonly int[] DefaultCounts = { 8, 60, 80, 48, 25 };

        private static readonly string[] RunNames =
        {
            "With pruning (stop if d² > 4r²)",
            "Without pruning (n − 1 bisectors)",
        };

        private Point2D[] sites = Array.Empty<Point2D>();
        private Rectangle2D area = Sites.SampleRectangle;
        private Point2D[] population = Array.Empty<Point2D>();
        private string description = "";
        private int selected;
        private bool updatingSite;

        // Output of the last computation.
        private CellResult result;
        private double elapsed, sortElapsed;                    // ms
        private Point2D[][] diagram;
        private double diagramElapsed;
        private int inside, served;
        private IReadOnlyList<CellStep> steps;                  // computed on demand
        private int stepIndex = -1;                             // −1: final result

        private int dragged = -1;
        private bool panning, panMoved;
        private Point panStart, rightDown;

        /// <summary>Creates the window.</summary>
        public MainForm()
        {
            InitializeComponent();
        }

        private bool Prune => cboRun.SelectedIndex != 1;

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Compile once, so that the first measured time does not include the JIT.
            Point2D[] sample = Sites.Sample();
            VoronoiCellBuilder.Compute(sample, 0, Sites.SampleRectangle, true);
            VoronoiCellBuilder.ComputeWithoutPruning(sample, 0, Sites.SampleRectangle);
            VoronoiCellBuilder.AllCells(sample, Sites.SampleRectangle);
            VoronoiCellBuilder.CountServed(sample, 0, sample);

            cboRun.Items.AddRange(RunNames);
            cboRun.SelectedIndex = 0;
            cboScenario.Items.AddRange(ScenarioNames);
            cboScenario.SelectedIndex = SampleScenario;         // generates the sites
        }

        // ------------------------------------------------------------------ sites

        private void cboScenario_SelectedIndexChanged(object sender, EventArgs e)
        {
            int scenario = cboScenario.SelectedIndex;
            nudCount.Enabled = scenario != SampleScenario;
            nudSeed.Enabled = scenario != SampleScenario && scenario != CircleScenario;
            nudCount.Value = DefaultCounts[scenario];
            Generate();
        }

        private void btnGenerate_Click(object sender, EventArgs e) => Generate();

        private static Point2D[] Generate(int scenario, int n, int seed, Rectangle2D r)
        {
            switch (scenario)
            {
                case SampleScenario: return Sites.Sample();
                case 1: return Sites.Uniform(n, seed, r);
                case 2: return Sites.Towns(n, seed, r);
                case 3: return Sites.JitteredGrid(n, seed, r);
                default: return Sites.Circle(n, r);
            }
        }

        private void Generate()
        {
            int scenario = cboScenario.SelectedIndex;
            int seed = (int)nudSeed.Value;
            area = scenario == SampleScenario ? Sites.SampleRectangle : Sites.Territory;
            sites = Generate(scenario, (int)nudCount.Value, seed, area);
            population = Sites.Population(PopulationSize, seed, area);
            description = ScenarioNames[scenario] + (nudSeed.Enabled ? $", seed {seed}" : "");
            canvas.FitView(area);
            // The cell of s0 for the sample and the circle; otherwise, the site closest to the center of R.
            int site = scenario == SampleScenario || scenario == CircleScenario
                ? 0 : VoronoiCellBuilder.NearestSite(sites, area.Center);
            stepIndex = -1;
            SetSites(site);
        }

        /// <summary>Takes new sites into account, selects <paramref name="site"/> and computes its cell.</summary>
        private void SetSites(int site)
        {
            updatingSite = true;
            nudSite.Maximum = Math.Max(0, sites.Length - 1);
            nudSite.Value = Math.Clamp(site, 0, sites.Length - 1);
            updatingSite = false;
            selected = (int)nudSite.Value;
            Compute();
        }

        private void nudSite_ValueChanged(object sender, EventArgs e)
        {
            if (updatingSite)
            {
                return;
            }
            selected = (int)nudSite.Value;
            Compute();
        }

        private void cboRun_SelectedIndexChanged(object sender, EventArgs e) => Compute();

        // ------------------------------------------------------------------ computation

        private void Compute()
        {
            if (cboRun.SelectedIndex < 0 || sites.Length == 0)
            {
                return;
            }
            Point2D[] S = sites;
            int i = selected;
            Rectangle2D r = area;
            bool prune = Prune;
            (result, elapsed) = Timed(() => prune
                ? VoronoiCellBuilder.Compute(S, i, r)
                : VoronoiCellBuilder.ComputeWithoutPruning(S, i, r));
            (_, sortElapsed) = Timed(() => VoronoiCellBuilder.SitesByDistance(S, i));
            if (chkDiagram.Checked && S.Length <= DiagramLimit)
            {
                (diagram, diagramElapsed) = Timed(() => VoronoiCellBuilder.AllCells(S, r));
            }
            else
            {
                diagram = null;
            }
            inside = Polygons.CountInside(result.Polygon, population);
            served = VoronoiCellBuilder.CountServed(S, i, population);

            steps = null;
            if (stepIndex >= 0)
            {
                EnsureSteps();
                stepIndex = steps == null ? -1 : Math.Min(stepIndex, steps.Count - 1);
            }
            UpdateView();
        }

        /// <summary>Records the iterations of the loop for the step mode, up to <see cref="StepLimit"/> sites.</summary>
        private void EnsureSteps()
        {
            if (steps != null || sites.Length > StepLimit)
            {
                return;
            }
            steps = (Prune
                ? VoronoiCellBuilder.Compute(sites, selected, area, recordSteps: true)
                : VoronoiCellBuilder.ComputeWithoutPruning(sites, selected, area, recordSteps: true)).Steps;
        }

        private static (T Result, double Milliseconds) Timed<T>(Func<T> function)
        {
            var watch = Stopwatch.StartNew();
            T value = function();
            watch.Stop();
            return (value, watch.Elapsed.TotalMilliseconds);
        }

        // ------------------------------------------------------------------ display

        private void UpdateView()
        {
            CellStep step = stepIndex >= 0 && steps != null && steps.Count > 0 ? steps[stepIndex] : null;
            canvas.Display(sites, area, selected, result, step, diagram, population);
            lblSitePoint.Text = sites.Length > 0 ? sites[selected].ToString(3) : "";
            if (step != null)
            {
                lblStep.Text = $"Iteration {stepIndex + 1} of {steps.Count}: site s{step.Site}, {Describe(step.Outcome)}";
                txtResults.Text = StepReport(step);
                txtResults.SelectionStart = txtResults.TextLength;
                txtResults.ScrollToCaret();
            }
            else
            {
                lblStep.Text = sites.Length > StepLimit
                    ? $"Step mode up to {StepLimit:N0} sites"
                    : $"Final result, after {result.SitesTested:N0} iteration{(result.SitesTested > 1 ? "s" : "")}";
                txtResults.Text = ResultReport();
            }
            btnPrevious.Enabled = sites.Length <= StepLimit && stepIndex != 0 && result.SitesTested > 0;
            btnNext.Enabled = sites.Length <= StepLimit && result.SitesTested > 0;
            btnResult.Enabled = stepIndex >= 0;
            lblStatus.Text = $"{description}: n = {sites.Length:N0} sites, cell of s{selected}: "
                + $"m = {result.Polygon.Length} vertices, area {result.Area:G5} ({100 * result.Area / area.Area:0.##} % of R), "
                + $"{result.BisectorsExamined:N0} bisector{(result.BisectorsExamined > 1 ? "s" : "")} examined";
        }

        /// <summary>For example "the 45 farther sites", "the farther site", "no farther site".</summary>
        private static string Farther(int count) =>
            count == 0 ? "no farther site" : count == 1 ? "the farther site" : $"the {count:N0} farther sites";

        private static string Describe(CellStepOutcome outcome) =>
            outcome == CellStepOutcome.Clipped ? "the bisector cuts the cell"
            : outcome == CellStepOutcome.Unchanged ? "cell unchanged"
            : "end of the loop";

        private string ResultReport()
        {
            int n = sites.Length;
            Point2D si = sites[selected];
            Point2D[] cell = result.Polygon;
            var text = new StringBuilder();
            text.AppendLine(description);
            text.AppendLine($"n = {n:N0} sites, R = {area}");
            text.AppendLine($"site i = s{selected} {si.ToString(3)}{(area.Contains(si) ? "" : ", outside R")}");
            text.AppendLine();

            text.AppendLine(RunNames[cboRun.SelectedIndex]);
            text.AppendLine($"bisectors examined: {result.BisectorsExamined:N0} of n − 1 = {n - 1:N0}");
            if (result.StopSite >= 0)
            {
                int j = result.StopSite;
                double d2 = Polygons.SquaredNorm(sites[j] - si);
                text.AppendLine($"stop on s{j}: ‖s{j} − s{selected}‖² = {d2:G6} > 4r² = {4 * result.RadiusSquared:G6}");
                text.AppendLine($"  bisectors not computed: s{j} and {Farther(n - 1 - result.SitesTested)}");
            }
            else if (Prune && n > 1 && cell.Length > 0)
            {
                text.AppendLine("every site examined: the pruning eliminated nothing");
            }
            if (result.FarthestVertex >= 0)
            {
                text.AppendLine($"r² = {result.RadiusSquared:G6}, farthest vertex {cell[result.FarthestVertex].ToString(3)}");
            }
            text.AppendLine();

            if (cell.Length == 0)
            {
                text.AppendLine("cell: empty, it does not meet R");
            }
            else
            {
                text.AppendLine($"cell: m = {cell.Length:N0} vertices, counterclockwise");
                if (cell.Length <= 30)
                {
                    for (int k = 0; k < cell.Length; k += 3)
                    {
                        text.AppendLine("  " + string.Join("  ", cell.Skip(k).Take(3).Select(v => v.ToString(3))));
                    }
                }
                text.AppendLine($"area {result.Area:G6} ({100 * result.Area / area.Area:0.##} % of R)");
                text.AppendLine($"perimeter {Polygons.Perimeter(cell):G6}");
            }
            text.AppendLine();

            text.AppendLine($"population: {inside:N0} of {population.Length:N0} inhabitants");
            text.AppendLine($"  in the cell ({100.0 * inside / Math.Max(1, population.Length):0.#} %)");
            text.AppendLine($"  without the cell, no closer site: {served:N0} ({(served == inside ? "same" : "DIFFERENT")})");
            text.AppendLine();

            text.AppendLine("cost");
            text.AppendLine($"  sort of the n − 1 sites          {sortElapsed:0.###} ms");
            text.AppendLine($"  whole computation                {elapsed:0.###} ms");
            text.AppendLine($"  vertex evaluations               {result.VertexEvaluations:N0}");
            text.AppendLine($"  sides cut (divisions)            {result.EdgesCut:N0}");
            text.AppendLine($"  largest cell during the loop     {result.MaxVertices:N0} vertices");

            if (diagram != null)
            {
                double total = diagram.Sum(c => Polygons.Area(c));
                text.AppendLine();
                text.AppendLine($"whole diagram: {n:N0} cells in {diagramElapsed:0.###} ms");
                text.AppendLine($"  mean number of vertices {diagram.Average(c => c.Length):0.00}");
                text.AppendLine($"  sum of the areas − area of R = {total - area.Area:G3}");
                text.AppendLine("  (cells computed independently)");
            }
            else if (chkDiagram.Checked)
            {
                text.AppendLine();
                text.AppendLine($"whole diagram: up to {DiagramLimit:N0} sites");
            }
            return text.ToString();
        }

        private string StepReport(CellStep step)
        {
            Point2D si = sites[selected];
            var text = new StringBuilder();
            text.AppendLine($"cell of s{selected} {si.ToString(3)}, {(Prune ? "with" : "without")} pruning");
            text.AppendLine();
            text.AppendLine($"iteration {step.Iteration + 1}: site s{step.Site} {sites[step.Site].ToString(3)}");
            text.AppendLine($"  ‖s{step.Site} − s{selected}‖² = {step.SquaredDistance:G6}, rank {step.Iteration + 1} by distance");
            text.AppendLine($"disk: r² = {step.RadiusSquared:G6} on the current cell");
            text.AppendLine($"  ({step.Before.Count} vertices)");
            if (step.Outcome == CellStepOutcome.Stop)
            {
                text.AppendLine($"test: {step.SquaredDistance:G6} > 4r² = {4 * step.RadiusSquared:G6}:");
                text.AppendLine("  the bisector misses the disk (dotted),");
                text.AppendLine("  and so do those of the farther sites");
                text.AppendLine("stop; bisectors not computed:");
                text.AppendLine($"  s{step.Site} and {Farther(sites.Length - 2 - step.Iteration)}");
            }
            else
            {
                text.AppendLine(Prune
                    ? $"test: {step.SquaredDistance:G6} ≤ 4r² = {4 * step.RadiusSquared:G6}: the bisector may cut"
                    : "test: skipped (no pruning)");
                text.AppendLine($"bisector (a, b, c) = {step.Bisector}");
                text.AppendLine(step.Outcome == CellStepOutcome.Unchanged
                    ? "clipping: every vertex on the side of s" + selected + ", cell unchanged"
                    : $"clipping: {step.EdgesCut} sides cut, {step.Before.Count} → {step.After.Count} vertices");
            }
            text.AppendLine();
            text.AppendLine("iterations so far:");
            int first = Math.Max(0, stepIndex - MaxListedSteps + 1);
            if (first > 0)
            {
                text.AppendLine($"  ... {first:N0} earlier iterations");
            }
            for (int t = first; t <= stepIndex; t++)
            {
                text.Append(t == stepIndex ? "► " : "  ");
                text.AppendLine(steps[t].ToString());
            }
            return text.ToString();
        }

        // ------------------------------------------------------------------ step mode

        private void btnNext_Click(object sender, EventArgs e)
        {
            EnsureSteps();
            if (steps == null || steps.Count == 0)
            {
                return;
            }
            stepIndex = stepIndex < steps.Count - 1 ? stepIndex + 1 : -1;
            UpdateView();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            EnsureSteps();
            if (steps == null || steps.Count == 0)
            {
                return;
            }
            stepIndex = stepIndex < 0 ? steps.Count - 1 : stepIndex - 1;
            UpdateView();
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            stepIndex = -1;
            UpdateView();
        }

        private void chkDiagram_CheckedChanged(object sender, EventArgs e)
        {
            canvas.ShowDiagram = chkDiagram.Checked;
            Compute();
        }

        private void chkDisk_CheckedChanged(object sender, EventArgs e) => canvas.ShowDisk = chkDisk.Checked;

        private void chkLabels_CheckedChanged(object sender, EventArgs e) => canvas.ShowLabels = chkLabels.Checked;

        private void chkPopulation_CheckedChanged(object sender, EventArgs e) =>
            canvas.ShowPopulation = chkPopulation.Checked;

        // ------------------------------------------------------------------ cost

        private void btnCost_Click(object sender, EventArgs e)
        {
            Rectangle2D r = Sites.Territory;
            var text = new StringBuilder();
            Cursor = Cursors.WaitCursor;
            try
            {
                const int cells = 40;
                text.AppendLine("Uniform sites, 40 km × 30 km, with pruning;");
                text.AppendLine($"mean over {cells} cells (max: largest value)");
                text.AppendLine();
                text.AppendLine($"{"n",8} {"bisect.",7} {"max",4} {"vert.",5} {"sort ms",8} {"all ms",7}");
                for (int n = 1000; n <= 256000; n *= 4)
                {
                    Point2D[] S = Sites.Uniform(n, 4, r);
                    var random = new Random(9);
                    double examined = 0, vertices = 0, sortMs = 0, totalMs = 0;
                    int maxExamined = 0;
                    for (int c = 0; c < cells; c++)
                    {
                        int i = random.Next(n);
                        (CellResult cr, double ms) = Timed(() => VoronoiCellBuilder.Compute(S, i, r));
                        (_, double sms) = Timed(() => VoronoiCellBuilder.SitesByDistance(S, i));
                        examined += cr.BisectorsExamined;
                        maxExamined = Math.Max(maxExamined, cr.BisectorsExamined);
                        vertices += cr.Polygon.Length;
                        sortMs += sms;
                        totalMs += ms;
                    }
                    text.AppendLine($"{n,8:N0} {examined / cells,7:0.0} {maxExamined,4} {vertices / cells,5:0.00} "
                        + $"{sortMs / cells,8:0.000} {totalMs / cells,7:0.000}");
                }
                text.AppendLine();
                text.AppendLine("The loop stops after a dozen bisectors");
                text.AppendLine("whatever n: the sort dominates.");
                text.AppendLine();

                text.AppendLine("Site surrounded on a circle (worst case)");
                text.AppendLine();
                text.AppendLine($"{"n",7} {"bisect.",7} {"vert.",6} {"evaluations",12} {"/n²",5} {"ms",7}");
                for (int n = 1001; n <= 16001; n = 2 * n - 1)
                {
                    Point2D[] S = Sites.Circle(n, r);
                    (CellResult cr, double ms) = Timed(() => VoronoiCellBuilder.Compute(S, 0, r));
                    text.AppendLine($"{n,7:N0} {cr.BisectorsExamined,7:N0} {cr.Polygon.Length,6:N0} "
                        + $"{cr.VertexEvaluations,12:N0} {cr.VertexEvaluations / ((double)n * n),5:0.00} {ms,7:0.0}");
                }
                text.AppendLine();
                text.AppendLine("Every bisector is examined and the cell");
                text.AppendLine("grows to n − 1 vertices: a constant ratio");
                text.AppendLine("evaluations / n² means a cost in Θ(n²).");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            txtResults.Text = text.ToString();
        }

        // ------------------------------------------------------------------ mouse

        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            canvas.Focus();
            if (e.Button == MouseButtons.Left)
            {
                int hit = canvas.SiteAt(e.Location);
                if (hit < 0)
                {
                    // A new site, selected, which can be dragged at once.
                    sites = sites.Append(canvas.ScreenToWorld(e.Location)).ToArray();
                    hit = sites.Length - 1;
                    MarkEdited();
                }
                dragged = hit;
                stepIndex = -1;
                SetSites(hit);
            }
            else if (e.Button == MouseButtons.Right)
            {
                panning = true;
                panMoved = false;
                panStart = rightDown = e.Location;
            }
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point2D world = canvas.ScreenToWorld(e.Location);
            lblMouse.Text = $"({world.X:G5}; {world.Y:G5})";
            if (dragged >= 0 && e.Button == MouseButtons.Left)
            {
                sites = (Point2D[])sites.Clone();
                sites[dragged] = world;
                MarkEdited();
                Compute();
            }
            else if (panning)
            {
                if (Math.Abs(e.X - rightDown.X) + Math.Abs(e.Y - rightDown.Y) > 3)
                {
                    panMoved = true;
                }
                canvas.Pan(e.X - panStart.X, e.Y - panStart.Y);
                panStart = e.Location;
            }
        }

        private void canvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragged = -1;
            }
            else if (e.Button == MouseButtons.Right)
            {
                panning = false;
                int hit = panMoved ? -1 : canvas.SiteAt(e.Location);
                if (hit >= 0 && sites.Length > 1)
                {
                    // Remove the site; the selection follows its site, or moves to s0.
                    sites = sites.Where((_, j) => j != hit).ToArray();
                    int site = hit == selected ? 0 : hit < selected ? selected - 1 : selected;
                    MarkEdited();
                    stepIndex = -1;
                    SetSites(site);
                }
            }
        }

        private void MarkEdited()
        {
            if (!description.EndsWith(" (edited)", StringComparison.Ordinal))
            {
                description += " (edited)";
            }
        }

        private void canvas_MouseWheel(object sender, MouseEventArgs e) =>
            canvas.ZoomAt(e.Location, Math.Pow(1.25, e.Delta / 120.0));

        private void canvas_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right || canvas.SiteAt(e.Location) < 0)
            {
                canvas.FitView(area);
            }
        }

        private void canvas_MouseLeave(object sender, EventArgs e) => lblMouse.Text = "";
    }
}
