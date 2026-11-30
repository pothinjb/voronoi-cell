using System;
using System.Collections.Generic;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Voronoi cell of a site restricted to a rectangle: the zone served by an antenna, a fire station or a school, i.e.
    /// the points of the area of study R closer to the site S[i] than to any other site.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The cell is the intersection of the n − 1 half-planes f_j(p) = (‖p − S[i]‖² − ‖p − S[j]‖²)/2 ≤ 0, bounded by
    /// the bisectors of [S[i] S[j]]. Starting from R, it is clipped by each of them (<see cref="PolygonClipping"/>).
    /// </para>
    /// <para>
    /// Pruning: the disk centered on S[i] whose radius r is the largest distance from S[i] to the vertices of the
    /// current cell contains the whole cell. The point of the bisector of [S[i] S[j]] closest to S[i] is the midpoint,
    /// at the distance ‖S[j] − S[i]‖/2: if ‖S[j] − S[i]‖² &gt; 4r², the bisector misses the disk and leaves the cell
    /// unchanged. The sites being processed by increasing distance to S[i], and the cell only shrinking, the loop can
    /// stop at the first such site. <see cref="ComputeWithoutPruning"/> clips by the n − 1 bisectors, for comparison.
    /// </para>
    /// <para>
    /// A site equal to S[i] gives the bisector (0, 0, 0): every f_k vanishes and the cell is unchanged. Two equal sites
    /// therefore have the same cell.
    /// </para>
    /// </remarks>
    public static class VoronoiCellBuilder
    {
        /// <summary>
        /// Largest absolute value allowed for a coordinate. Below 10^75, the coefficients of a bisector are below
        /// 2·10^75 (a, b) and 4·10^150 (c), the values f[k] and the squared distances below 10^152: no computation
        /// overflows.
        /// </summary>
        public const double MaxCoordinate = 1e75;

        /// <summary>
        /// Computes V(S[i]) ∩ R with the pruning: the loop stops at the first site S[j] with ‖S[j] − S[i]‖² &gt; 4r².
        /// </summary>
        /// <param name="sites">The sites S[0:n−1]; they are copied, never modified. Equal sites are allowed.</param>
        /// <param name="i">Index of the site whose cell is computed.</param>
        /// <param name="R">Area of study, with x0 &lt; x1 and y0 &lt; y1. S[i] may lie outside it.</param>
        /// <param name="recordSteps">Records the iterations of the loop in <see cref="CellResult.Steps"/>.</param>
        public static CellResult Compute(IReadOnlyList<Point2D> sites, int i, Rectangle2D R, bool recordSteps = false)
        {
            Point2D[] S = CheckedCopy(sites, nameof(sites));
            CheckIndex(S, i, nameof(i));
            CheckRectangle(R, nameof(R));
            return Cell(S, i, R, true, recordSteps);
        }

        /// <summary>
        /// Computes V(S[i]) ∩ R by clipping R with the n − 1 bisectors, in the same order as <see cref="Compute"/> but
        /// without the stopping test: the same cell, at a cost in Θ(n m).
        /// </summary>
        /// <inheritdoc cref="Compute" path="/param"/>
        public static CellResult ComputeWithoutPruning(IReadOnlyList<Point2D> sites, int i, Rectangle2D R,
            bool recordSteps = false)
        {
            Point2D[] S = CheckedCopy(sites, nameof(sites));
            CheckIndex(S, i, nameof(i));
            CheckRectangle(R, nameof(R));
            return Cell(S, i, R, false, recordSteps);
        }

        /// <summary>
        /// The cells of every site, each computed independently by <see cref="Compute"/>: the Voronoi diagram restricted
        /// to R, in time O(n² log n). Computed independently, two neighboring cells do not have exactly the same
        /// vertices: they may overlap or leave a thin gap between them.
        /// </summary>
        public static Point2D[][] AllCells(IReadOnlyList<Point2D> sites, Rectangle2D R)
        {
            Point2D[] S = CheckedCopy(sites, nameof(sites));
            CheckRectangle(R, nameof(R));
            var cells = new Point2D[S.Length][];
            for (int i = 0; i < S.Length; i++)
            {
                cells[i] = Cell(S, i, R, true, false).Polygon;
            }
            return cells;
        }

        /// <summary>
        /// The indices j ≠ i sorted by increasing ‖S[j] − S[i]‖², ties by increasing index, in time O(n log n): the
        /// order in which the bisectors are examined.
        /// </summary>
        public static int[] SitesByDistance(IReadOnlyList<Point2D> sites, int i)
        {
            Point2D[] S = CheckedCopy(sites, nameof(sites));
            CheckIndex(S, i, nameof(i));
            return SortByDistance(S, i, out _);
        }

        /// <summary>
        /// Index of the site closest to <paramref name="p"/>, the smallest one in case of a tie, by examining every site:
        /// the antenna that serves a phone at p, found without the cells.
        /// </summary>
        public static int NearestSite(IReadOnlyList<Point2D> sites, Point2D p)
        {
            if (sites == null)
            {
                throw new ArgumentNullException(nameof(sites));
            }
            int best = -1;
            double bestD2 = double.PositiveInfinity;
            for (int j = 0; j < sites.Count; j++)
            {
                double d2 = Polygons.SquaredNorm(p - sites[j]);
                if (d2 < bestD2)
                {
                    best = j;
                    bestD2 = d2;
                }
            }
            return best;
        }

        /// <summary>
        /// Number of points p for which no site is strictly closer than S[i], i.e. of points of V(S[i]): the population
        /// served by the site, counted without the cell, to check <see cref="Polygons.CountInside"/>.
        /// </summary>
        /// <remarks>
        /// The sites are scanned by increasing distance to S[i], with the argument of the pruning: if
        /// ‖S[j] − S[i]‖ &gt; 2‖p − S[i]‖, then ‖p − S[j]‖ ≥ ‖S[j] − S[i]‖ − ‖p − S[i]‖ &gt; ‖p − S[i]‖, for S[j] and
        /// every farther site. A point outside the cell is usually rejected by one of the first sites.
        /// </remarks>
        public static int CountServed(IReadOnlyList<Point2D> sites, int i, IReadOnlyList<Point2D> points)
        {
            Point2D[] S = CheckedCopy(sites, nameof(sites));
            CheckIndex(S, i, nameof(i));
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }
            int[] order = SortByDistance(S, i, out double[] siteD2);
            Point2D si = S[i];
            int count = 0;
            foreach (Point2D p in points)
            {
                double d2 = Polygons.SquaredNorm(p - si);
                bool served = true;
                for (int t = 0; t < order.Length && siteD2[t] <= 4 * d2; t++)
                {
                    if (Polygons.SquaredNorm(p - S[order[t]]) < d2)
                    {
                        served = false;
                        break;
                    }
                }
                if (served)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>The cell of S[i], with or without the pruning, on validated arguments.</summary>
        private static CellResult Cell(Point2D[] S, int i, Rectangle2D R, bool prune, bool recordSteps)
        {
            Point2D si = S[i];
            Point2D[] Q = R.Corners();                                  // the cell starts as the whole rectangle
            int[] order = SortByDistance(S, i, out double[] siteD2);    // the closest sites first
            List<CellStep> steps = recordSteps ? new List<CellStep>() : null;
            int tested = 0, examined = 0, stopSite = -1, maxVertices = Q.Length;
            long evaluations = 0, edgesCut = 0;

            for (int t = 0; t < order.Length; t++)
            {
                if (Q.Length == 0)
                {
                    break;                                              // the cell does not meet R (S[i] outside R)
                }
                int j = order[t];
                double r2 = double.NaN;
                if (prune || recordSteps)
                {
                    r2 = Polygons.FarthestVertex(Q, si).SquaredDistance;    // disk centered on S[i] containing the cell
                    if (prune)
                    {
                        evaluations += Q.Length;
                    }
                }
                tested++;
                if (prune && siteD2[t] > 4 * r2)                        // the bisector misses the disk
                {
                    stopSite = j;
                    steps?.Add(new CellStep(t, j, siteD2[t], r2, CellStepOutcome.Stop,
                        CartesianLine.PerpendicularBisector(si, S[j]), 0, Q, Q));
                    break;                                              // and so do those of the farther sites
                }
                CartesianLine h = CartesianLine.PerpendicularBisector(si, S[j]);
                Point2D[] next = PolygonClipping.Clip(Q, h, out int cut);           // Q ∩ {h ≤ 0}
                examined++;
                evaluations += Q.Length;
                edgesCut += cut;
                // Every vertex kept and no crossing point: every f_k ≤ 0, the cell is unchanged.
                CellStepOutcome outcome = cut == 0 && next.Length == Q.Length
                    ? CellStepOutcome.Unchanged : CellStepOutcome.Clipped;
                steps?.Add(new CellStep(t, j, siteD2[t], r2, outcome, h, cut, Q, next));
                Q = next;
                maxVertices = Math.Max(maxVertices, Q.Length);
            }
            return new CellResult(i, si, Q, order, tested, examined, stopSite, evaluations, edgesCut, maxVertices,
                steps);
        }

        /// <summary>The indices j ≠ i by increasing (‖S[j] − S[i]‖², j), and these squared distances.</summary>
        private static int[] SortByDistance(Point2D[] S, int i, out double[] squaredDistances)
        {
            int n = S.Length;
            var keys = new (double SquaredDistance, int Index)[n - 1];
            for (int j = 0, t = 0; j < n; j++)
            {
                if (j != i)
                {
                    keys[t++] = (Polygons.SquaredNorm(S[j] - S[i]), j);
                }
            }
            Array.Sort(keys);                                           // lexicographic order: distance, then index
            var order = new int[n - 1];
            squaredDistances = new double[n - 1];
            for (int t = 0; t < keys.Length; t++)
            {
                order[t] = keys[t].Index;
                squaredDistances[t] = keys[t].SquaredDistance;
            }
            return order;
        }

        private static Point2D[] CheckedCopy(IReadOnlyList<Point2D> sites, string paramName)
        {
            if (sites == null)
            {
                throw new ArgumentNullException(paramName);
            }
            var S = new Point2D[sites.Count];
            for (int j = 0; j < S.Length; j++)
            {
                Point2D p = sites[j];
                if (!p.IsFinite || Math.Abs(p.X) > MaxCoordinate || Math.Abs(p.Y) > MaxCoordinate)
                {
                    throw new ArgumentOutOfRangeException(paramName,
                        $"Site {j} = {p}: coordinates must be finite and not exceed {MaxCoordinate:E0} in absolute value.");
                }
                S[j] = p;
            }
            return S;
        }

        private static void CheckIndex(Point2D[] S, int i, string paramName)
        {
            if (i < 0 || i >= S.Length)
            {
                throw new ArgumentOutOfRangeException(paramName, i, $"The index of the site must lie in [0; {S.Length - 1}].");
            }
        }

        private static void CheckRectangle(Rectangle2D R, string paramName)
        {
            if (!R.IsValid || Math.Abs(R.X0) > MaxCoordinate || Math.Abs(R.X1) > MaxCoordinate
                || Math.Abs(R.Y0) > MaxCoordinate || Math.Abs(R.Y1) > MaxCoordinate)
            {
                throw new ArgumentOutOfRangeException(paramName, R,
                    $"The rectangle must satisfy x0 < x1 and y0 < y1, with bounds not exceeding {MaxCoordinate:E0}.");
            }
        }
    }
}
