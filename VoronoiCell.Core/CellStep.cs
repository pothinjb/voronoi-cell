using System.Collections.Generic;
using System.Globalization;

namespace VoronoiCell.Core
{
    /// <summary>What one iteration of the loop of <see cref="VoronoiCellBuilder"/> did with the site S[j].</summary>
    public enum CellStepOutcome
    {
        /// <summary>The bisector cuts the cell: at least one vertex is removed.</summary>
        Clipped,

        /// <summary>
        /// The bisector is computed and the clipping made, but every vertex lies on the side of S[i]: the cell is
        /// unchanged, like the clipping by the bisector of s0 and s6 in <see cref="Sites.Sample"/>.
        /// </summary>
        Unchanged,

        /// <summary>‖S[j] − S[i]‖² &gt; 4r²: the bisector misses the disk that contains the cell, and so do those of the
        /// farther sites; the loop ends.</summary>
        Stop,
    }

    /// <summary>
    /// One iteration of the loop of <see cref="VoronoiCellBuilder"/>: the site S[j], the radius of the disk that contains
    /// the cell, and the effect of the clipping.
    /// </summary>
    public sealed class CellStep
    {
        internal CellStep(int iteration, int site, double squaredDistance, double radiusSquared, CellStepOutcome outcome,
            CartesianLine bisector, int edgesCut, Point2D[] before, Point2D[] after)
        {
            Iteration = iteration;
            Site = site;
            SquaredDistance = squaredDistance;
            RadiusSquared = radiusSquared;
            Outcome = outcome;
            Bisector = bisector;
            EdgesCut = edgesCut;
            Before = before;
            After = after;
        }

        /// <summary>Rank of the iteration, from 0: S[j] is the (Iteration + 1)-th closest site to S[i].</summary>
        public int Iteration { get; }

        /// <summary>Index j of the site.</summary>
        public int Site { get; }

        /// <summary>‖S[j] − S[i]‖², the key by which the sites are sorted.</summary>
        public double SquaredDistance { get; }

        /// <summary>r² = max_k ‖Q[k] − S[i]‖², computed on the cell <see cref="Before"/>.</summary>
        public double RadiusSquared { get; }

        /// <summary>Effect of the iteration.</summary>
        public CellStepOutcome Outcome { get; }

        /// <summary>The bisector of S[i] and S[j]; computed for drawing even when the loop stops.</summary>
        public CartesianLine Bisector { get; }

        /// <summary>Number of sides cut, i.e. of crossing points inserted; 0 for <see cref="CellStepOutcome.Stop"/>.</summary>
        public int EdgesCut { get; }

        /// <summary>The cell Q before the iteration.</summary>
        public IReadOnlyList<Point2D> Before { get; }

        /// <summary>The cell Q after the iteration; the same as <see cref="Before"/> if the loop stops.</summary>
        public IReadOnlyList<Point2D> After { get; }

        /// <summary>For example <c>s3: 18 ≤ 4r² = 260, 2 sides cut, 5 → 4 vertices</c>.</summary>
        public override string ToString()
        {
            var c = CultureInfo.InvariantCulture;
            string test = string.Format(c, "{0:0.###} {1} 4r² = {2:0.###}", SquaredDistance,
                Outcome == CellStepOutcome.Stop ? ">" : "≤", 4 * RadiusSquared);
            switch (Outcome)
            {
                case CellStepOutcome.Stop:
                    return string.Format(c, "s{0}: {1}, stop", Site, test);
                case CellStepOutcome.Unchanged:
                    return string.Format(c, "s{0}: {1}, cell unchanged", Site, test);
                default:
                    return string.Format(c, "s{0}: {1}, {2} side{3} cut, {4} → {5} vertices", Site, test, EdgesCut,
                        EdgesCut > 1 ? "s" : "", Before.Count, After.Count);
            }
        }
    }
}
