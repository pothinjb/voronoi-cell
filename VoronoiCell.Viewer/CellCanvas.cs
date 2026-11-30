using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using VoronoiCell.Core;

namespace VoronoiCell.Viewer
{
    /// <summary>
    /// Draws the cell of a site: the area of study R, the whole diagram in gray, the cell in blue, the disk of radius r
    /// dotted and the bisector that stops the loop dashed in red, with its point m closest to the site. In step mode, it
    /// draws one iteration of the loop: the cell before it, the part that the bisector removes in light red, the
    /// bisector, and the disk that contains the cell. The world coordinates (y upwards) are mapped to the control by a
    /// uniform scale, so that distances and right angles look right.
    /// </summary>
    public class CellCanvas : Control
    {
        private const int Border = 24;

        /// <summary>Beyond this number of sites, the labels sⱼ are not written.</summary>
        public const int MaxLabeledSites = 60;

        /// <summary>Beyond this number of vertices, the vertices of the cell are not marked.</summary>
        private const int MaxMarkedVertices = 200;

        /// <summary>Largest zoom, relative to the view that fits R: keeps the screen coordinates within GDI+ limits.</summary>
        private const double MaxZoom = 2000;

        private static readonly Font LabelFont = new Font("Segoe UI", 8.5f);
        private static readonly Font SelectedFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        private static readonly Color DiagramColor = Color.FromArgb(160, 160, 160);
        private static readonly Color CellFill = Color.FromArgb(214, 226, 250);
        private static readonly Color CellEdge = Color.FromArgb(30, 70, 170);
        private static readonly Color RemovedFill = Color.FromArgb(250, 214, 214);
        private static readonly Color CutColor = Color.FromArgb(180, 30, 30);
        private static readonly Color UnchangedColor = Color.FromArgb(30, 130, 50);
        private static readonly Color DiskColor = Color.FromArgb(70, 70, 70);
        private static readonly Color PeopleColor = Color.FromArgb(150, 205, 205, 205);
        private static readonly Color ServedColor = Color.FromArgb(170, 30, 70, 170);

        private IReadOnlyList<Point2D> sites = Array.Empty<Point2D>();
        private Rectangle2D area = new Rectangle2D(0, 1, 0, 1);
        private int selected = -1;
        private CellResult result;
        private CellStep step;
        private IReadOnlyList<Point2D[]> diagram;
        private IReadOnlyList<Point2D> population;
        private bool showDiagram = true;
        private bool showDisk = true;
        private bool showLabels = true;
        private bool showPopulation;

        private double viewX = -1, viewY = -1, viewWidth = 2, viewHeight = 2;
        private double fitWidth = 2;

        /// <summary>Creates an empty canvas.</summary>
        public CellCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        /// <summary>Draws the cells of all the sites in gray.</summary>
        [DefaultValue(true)]
        [Description("Draws the cells of all the sites in gray.")]
        public bool ShowDiagram
        {
            get => showDiagram;
            set { showDiagram = value; Invalidate(); }
        }

        /// <summary>Draws the disk of radius r centered on the site, and the bisector that stops the loop.</summary>
        [DefaultValue(true)]
        [Description("Draws the disk of radius r and the bisector that stops the loop.")]
        public bool ShowDisk
        {
            get => showDisk;
            set { showDisk = value; Invalidate(); }
        }

        /// <summary>Writes sⱼ next to each site (up to 60 sites).</summary>
        [DefaultValue(true)]
        [Description("Writes the index of each site.")]
        public bool ShowLabels
        {
            get => showLabels;
            set { showLabels = value; Invalidate(); }
        }

        /// <summary>Draws the inhabitants, those of the cell in blue.</summary>
        [DefaultValue(false)]
        [Description("Draws the inhabitants, those of the cell in blue.")]
        public bool ShowPopulation
        {
            get => showPopulation;
            set { showPopulation = value; Invalidate(); }
        }

        /// <summary>Sets what the canvas draws.</summary>
        /// <param name="sites">The sites S[0:n−1].</param>
        /// <param name="area">The area of study R.</param>
        /// <param name="selected">Index i of the site whose cell is shown.</param>
        /// <param name="result">The cell of S[i], or null.</param>
        /// <param name="step">The current iteration in step mode, or null for the final result.</param>
        /// <param name="diagram">The cells of every site, or null.</param>
        /// <param name="population">The inhabitants, or null.</param>
        public void Display(IReadOnlyList<Point2D> sites, Rectangle2D area, int selected, CellResult result, CellStep step,
            IReadOnlyList<Point2D[]> diagram, IReadOnlyList<Point2D> population)
        {
            this.sites = sites ?? Array.Empty<Point2D>();
            this.area = area;
            this.selected = selected;
            this.result = result;
            this.step = step;
            this.diagram = diagram;
            this.population = population;
            Invalidate();
        }

        /// <summary>Centers the view on the rectangle, with a small margin.</summary>
        public void FitView(Rectangle2D r)
        {
            double size = Math.Max(r.Width, r.Height);
            double margin = 0.03 * size;
            viewX = r.X0 - margin;
            viewY = r.Y0 - margin;
            viewWidth = r.Width + 2 * margin;
            viewHeight = r.Height + 2 * margin;
            fitWidth = Math.Max(viewWidth, viewHeight);
            Invalidate();
        }

        /// <summary>Zooms by <paramref name="factor"/> (&gt; 1 to zoom in) around the world point under the cursor.</summary>
        public void ZoomAt(Point screen, double factor)
        {
            double size = Math.Max(viewWidth, viewHeight) / factor;
            if (size < fitWidth / MaxZoom || size > fitWidth * 20)
            {
                return;
            }
            Point2D center = ScreenToWorld(screen);
            viewX = center.X - (center.X - viewX) / factor;
            viewY = center.Y - (center.Y - viewY) / factor;
            viewWidth /= factor;
            viewHeight /= factor;
            Invalidate();
        }

        /// <summary>Moves the view by a displacement of the mouse, in screen pixels.</summary>
        public void Pan(int dx, int dy)
        {
            double s = PixelsPerUnit;
            viewX -= dx / s;
            viewY += dy / s;
            Invalidate();
        }

        /// <summary>Number of screen pixels per world unit.</summary>
        public double PixelsPerUnit
        {
            get
            {
                double w = Math.Max(1, ClientSize.Width - 2 * Border);
                double h = Math.Max(1, ClientSize.Height - 2 * Border);
                return Math.Min(w / viewWidth, h / viewHeight);
            }
        }

        /// <summary>Screen position of a world point.</summary>
        public PointF WorldToScreen(Point2D p)
        {
            double s = PixelsPerUnit;
            double cx = viewX + viewWidth / 2, cy = viewY + viewHeight / 2;
            return new PointF((float)(ClientSize.Width / 2.0 + (p.X - cx) * s),
                              (float)(ClientSize.Height / 2.0 - (p.Y - cy) * s));
        }

        /// <summary>World point under a screen position.</summary>
        public Point2D ScreenToWorld(Point screen)
        {
            double s = PixelsPerUnit;
            double cx = viewX + viewWidth / 2, cy = viewY + viewHeight / 2;
            return new Point2D(cx + (screen.X - ClientSize.Width / 2.0) / s,
                               cy - (screen.Y - ClientSize.Height / 2.0) / s);
        }

        /// <summary>Index of the site closest to a screen position, within <paramref name="pixels"/>, or −1.</summary>
        public int SiteAt(Point screen, float pixels = 7)
        {
            int best = -1;
            float bestD2 = pixels * pixels;
            for (int j = 0; j < sites.Count; j++)
            {
                PointF p = WorldToScreen(sites[j]);
                float dx = p.X - screen.X, dy = p.Y - screen.Y, d2 = dx * dx + dy * dy;
                if (d2 <= bestD2)
                {
                    best = j;
                    bestD2 = d2;
                }
            }
            return best;
        }

        private PointF[] ToScreen(IReadOnlyList<Point2D> points)
        {
            var result = new PointF[points.Count];
            for (int k = 0; k < result.Length; k++)
            {
                result[k] = WorldToScreen(points[k]);
            }
            return result;
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (sites.Count == 0)
            {
                TextRenderer.DrawText(g, "Click to add a site", Font, ClientRectangle, Color.Gray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            IReadOnlyList<Point2D> cell = step != null ? step.After : result?.Polygon;
            if (step != null)
            {
                FillPolygon(g, step.Before, RemovedFill);
            }
            FillPolygon(g, cell, CellFill);
            if (showPopulation)
            {
                DrawPopulation(g, cell);
            }
            if (showDiagram && diagram != null)
            {
                DrawDiagram(g);
            }
            DrawArea(g);
            if (step != null)
            {
                DrawPolygonOutline(g, step.Before, Color.FromArgb(200, 120, 120), 1f, DashStyle.Dash);
            }
            DrawPolygonOutline(g, cell, CellEdge, 2f, DashStyle.Solid);
            if (step != null)
            {
                DrawStep(g);
            }
            else if (showDisk && result != null)
            {
                DrawFinalPruning(g);
            }
            DrawSites(g);
            DrawLabels(g);
        }

        private void FillPolygon(Graphics g, IReadOnlyList<Point2D> polygon, Color color)
        {
            if (polygon == null || polygon.Count < 3)
            {
                return;
            }
            using var brush = new SolidBrush(color);
            g.FillPolygon(brush, ToScreen(polygon));
        }

        private void DrawPolygonOutline(Graphics g, IReadOnlyList<Point2D> polygon, Color color, float width, DashStyle dash)
        {
            if (polygon == null || polygon.Count < 2)
            {
                return;
            }
            using var pen = new Pen(color, width) { DashStyle = dash, LineJoin = LineJoin.Round };
            g.DrawPolygon(pen, ToScreen(polygon));
            if (dash == DashStyle.Solid && polygon.Count <= MaxMarkedVertices)
            {
                using var brush = new SolidBrush(color);
                foreach (Point2D v in polygon)
                {
                    PointF s = WorldToScreen(v);
                    g.FillRectangle(brush, s.X - 2, s.Y - 2, 4, 4);
                }
            }
        }

        private void DrawDiagram(Graphics g)
        {
            using var pen = new Pen(DiagramColor, 1f);
            foreach (Point2D[] c in diagram)
            {
                if (c.Length >= 2)
                {
                    g.DrawPolygon(pen, ToScreen(c));
                }
            }
        }

        private void DrawArea(Graphics g)
        {
            PointF a = WorldToScreen(new Point2D(area.X0, area.Y1)), b = WorldToScreen(new Point2D(area.X1, area.Y0));
            using var pen = new Pen(Color.Black, 1.2f);
            g.DrawRectangle(pen, a.X, a.Y, b.X - a.X, b.Y - a.Y);
            g.DrawString("R", SelectedFont, Brushes.Black, a.X + 4, a.Y + 3);
        }

        /// <summary>Inhabitants as small squares, those inside the cell in blue.</summary>
        private void DrawPopulation(Graphics g, IReadOnlyList<Point2D> cell)
        {
            if (population == null || population.Count == 0)
            {
                return;
            }
            var outside = new List<RectangleF>(population.Count);
            var inside = new List<RectangleF>();
            const float size = 2f;
            foreach (Point2D p in population)
            {
                PointF s = WorldToScreen(p);
                if (s.X < -2 || s.Y < -2 || s.X > ClientSize.Width + 2 || s.Y > ClientSize.Height + 2)
                {
                    continue;
                }
                var r = new RectangleF(s.X - size / 2, s.Y - size / 2, size, size);
                if (cell != null && Polygons.ContainsConvex(cell, p))
                {
                    inside.Add(r);
                }
                else
                {
                    outside.Add(r);
                }
            }
            SmoothingMode mode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            using (var brush = new SolidBrush(PeopleColor))
            {
                if (outside.Count > 0)
                {
                    g.FillRectangles(brush, outside.ToArray());
                }
            }
            using (var brush = new SolidBrush(ServedColor))
            {
                if (inside.Count > 0)
                {
                    g.FillRectangles(brush, inside.ToArray());
                }
            }
            g.SmoothingMode = mode;
        }

        /// <summary>
        /// The disk of radius r (dotted), the radius drawn to the farthest vertex, and the bisector of the site that ended
        /// the loop (dashed red) with its point m closest to S[i].
        /// </summary>
        private void DrawFinalPruning(Graphics g)
        {
            Point2D si = sites[selected];
            if (result.FarthestVertex >= 0)
            {
                DrawDisk(g, si, result.RadiusSquared, result.Polygon[result.FarthestVertex]);
            }
            if (result.StopSite >= 0)
            {
                Point2D sj = sites[result.StopSite];
                DrawBisector(g, si, sj, CutColor, DashStyle.Dash, true);
            }
        }

        private void DrawDisk(Graphics g, Point2D center, double radiusSquared, Point2D farthest)
        {
            float r = (float)(Math.Sqrt(radiusSquared) * PixelsPerUnit);
            if (r < 1 || r > 1e6)
            {
                return;
            }
            PointF c = WorldToScreen(center);
            using var pen = new Pen(DiskColor, 1f) { DashStyle = DashStyle.Dot };
            g.DrawEllipse(pen, c.X - r, c.Y - r, 2 * r, 2 * r);
            PointF f = WorldToScreen(farthest);
            g.DrawLine(pen, c, f);
            using var brush = new SolidBrush(DiskColor);
            g.DrawString("r", LabelFont, brush, (c.X + f.X) / 2 + 3, (c.Y + f.Y) / 2 - 8);
        }

        /// <summary>
        /// The bisector of [si sj], within R (or across the view if it misses R), and optionally the segment [si sj]
        /// dotted with its midpoint m: the point of the bisector closest to si.
        /// </summary>
        private void DrawBisector(Graphics g, Point2D si, Point2D sj, Color color, DashStyle dash, bool markMidpoint)
        {
            if (si == sj)
            {
                return;
            }
            Point2D m = 0.5 * (si + sj);
            Point2D u = sj - si;
            var direction = new Point2D(-u.Y, u.X);
            double length = Math.Sqrt(Polygons.SquaredNorm(direction));
            direction = (1 / length) * direction;
            using var pen = new Pen(color, 1.6f) { DashStyle = dash };
            if (ClipLine(m, direction, area, out Point2D a, out Point2D b))
            {
                g.DrawLine(pen, WorldToScreen(a), WorldToScreen(b));
            }
            else
            {
                double far = 2 * Math.Max(viewWidth, viewHeight);
                using var thin = new Pen(Color.FromArgb(120, color), 1f) { DashStyle = DashStyle.Dash };
                g.DrawLine(thin, WorldToScreen(m + (-far) * direction), WorldToScreen(m + far * direction));
            }
            if (markMidpoint)
            {
                using var dotted = new Pen(Color.FromArgb(150, color), 1f) { DashStyle = DashStyle.Dot };
                g.DrawLine(dotted, WorldToScreen(si), WorldToScreen(sj));
                PointF s = WorldToScreen(m);
                using var brush = new SolidBrush(color);
                g.FillEllipse(brush, s.X - 3, s.Y - 3, 6, 6);
                g.DrawString("m", LabelFont, brush, s.X + 4, s.Y - 16);
            }
        }

        /// <summary>
        /// The segment of the line through <paramref name="p"/> of unit direction <paramref name="d"/> inside the
        /// rectangle, by intersecting the parameter intervals of the two slabs; false if the line misses it.
        /// </summary>
        private static bool ClipLine(Point2D p, Point2D d, Rectangle2D r, out Point2D a, out Point2D b)
        {
            double tMin = double.NegativeInfinity, tMax = double.PositiveInfinity;
            if (!Slab(p.X, d.X, r.X0, r.X1, ref tMin, ref tMax) || !Slab(p.Y, d.Y, r.Y0, r.Y1, ref tMin, ref tMax))
            {
                a = b = default;
                return false;
            }
            a = p + tMin * d;
            b = p + tMax * d;
            return true;
        }

        private static bool Slab(double origin, double direction, double low, double high, ref double tMin, ref double tMax)
        {
            if (Math.Abs(direction) < 1e-15)
            {
                return origin >= low && origin <= high;
            }
            double t0 = (low - origin) / direction, t1 = (high - origin) / direction;
            if (t0 > t1)
            {
                (t0, t1) = (t1, t0);
            }
            tMin = Math.Max(tMin, t0);
            tMax = Math.Min(tMax, t1);
            return tMin <= tMax;
        }

        /// <summary>
        /// One iteration: the disk computed on the cell before it, the bisector (red if it cuts the cell, green if it
        /// leaves it unchanged, dashed red if it misses the disk and ends the loop), and its point m.
        /// </summary>
        private void DrawStep(Graphics g)
        {
            Point2D si = sites[selected];
            if (step.Site >= sites.Count)
            {
                return;
            }
            Point2D sj = sites[step.Site];
            if (showDisk && !double.IsNaN(step.RadiusSquared))
            {
                (int vertex, _) = Polygons.FarthestVertex(step.Before, si);
                if (vertex >= 0)
                {
                    DrawDisk(g, si, step.RadiusSquared, step.Before[vertex]);
                }
            }
            switch (step.Outcome)
            {
                case CellStepOutcome.Stop:
                    DrawBisector(g, si, sj, CutColor, DashStyle.Dash, true);
                    break;
                case CellStepOutcome.Unchanged:
                    DrawBisector(g, si, sj, UnchangedColor, DashStyle.Solid, true);
                    break;
                default:
                    DrawBisector(g, si, sj, CutColor, DashStyle.Solid, true);
                    break;
            }
        }

        /// <summary>
        /// Sites as black dots, the site S[i] in blue; in step mode, the sites already processed are ringed and the
        /// current one is colored as its bisector.
        /// </summary>
        private void DrawSites(Graphics g)
        {
            int n = sites.Count;
            float r = n > 2000 ? 1.5f : n > 300 ? 2.2f : 3f;
            if (n > 5000)
            {
                var squares = new RectangleF[n];
                for (int j = 0; j < n; j++)
                {
                    PointF s = WorldToScreen(sites[j]);
                    squares[j] = new RectangleF(s.X - 1, s.Y - 1, 2, 2);
                }
                g.FillRectangles(Brushes.Black, squares);
            }
            else
            {
                foreach (Point2D p in sites)
                {
                    PointF s = WorldToScreen(p);
                    g.FillEllipse(Brushes.Black, s.X - r, s.Y - r, 2 * r, 2 * r);
                }
            }

            if (step != null && result?.Order != null && n <= 5000)
            {
                using var ring = new Pen(Color.FromArgb(90, 90, 90), 1f);
                for (int t = 0; t < step.Iteration && t < result.Order.Length; t++)
                {
                    PointF s = WorldToScreen(sites[result.Order[t]]);
                    g.DrawEllipse(ring, s.X - r - 3, s.Y - r - 3, 2 * r + 6, 2 * r + 6);
                }
                if (step.Site < n)
                {
                    PointF s = WorldToScreen(sites[step.Site]);
                    Color color = step.Outcome == CellStepOutcome.Unchanged ? UnchangedColor : CutColor;
                    using var brush = new SolidBrush(color);
                    float rc = r + 1.5f;
                    g.FillEllipse(brush, s.X - rc, s.Y - rc, 2 * rc, 2 * rc);
                }
            }

            if (selected >= 0 && selected < n)
            {
                PointF s = WorldToScreen(sites[selected]);
                float rs = r + 1.8f;
                using var brush = new SolidBrush(CellEdge);
                g.FillEllipse(brush, s.X - rs, s.Y - rs, 2 * rs, 2 * rs);
            }
        }

        private void DrawLabels(Graphics g)
        {
            int n = sites.Count;
            if (!showLabels || n > MaxLabeledSites)
            {
                return;
            }
            using var blue = new SolidBrush(CellEdge);
            for (int j = 0; j < n; j++)
            {
                PointF s = WorldToScreen(sites[j]);
                string text = "s" + j.ToString(CultureInfo.InvariantCulture);
                bool isSelected = j == selected;
                Font font = isSelected ? SelectedFont : LabelFont;
                Brush brush = isSelected ? blue : Brushes.Black;
                if (step != null && j == step.Site)
                {
                    brush = step.Outcome == CellStepOutcome.Unchanged ? Brushes.ForestGreen : Brushes.Firebrick;
                }
                g.DrawString(text, font, brush, s.X + 4, s.Y - 17);
            }
        }
    }
}
