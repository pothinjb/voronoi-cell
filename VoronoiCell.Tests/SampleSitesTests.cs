using System;
using System.Collections.Generic;
using System.Linq;
using VoronoiCell.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VoronoiCell.Tests
{
    /// <summary>
    /// The 8 sample sites of <see cref="Sites.Sample"/>: the cell of s0, iteration by iteration, and the whole
    /// diagram.
    /// </summary>
    [TestClass]
    public class SampleSitesTests
    {
        /// <summary>Coordinates rounded to three decimals, as the viewer displays them.</summary>
        private const double Rounding = 0.0005;

        private const double Exact = 1e-12;

        private static readonly Point2D[] S = Sites.Sample();
        private static readonly Rectangle2D R = Sites.SampleRectangle;

        /// <summary>The cell of s0, with exact rational vertices: (315/38; 211/38), (85/18; 58/9), (10/3; 11/3), (6; 1), (26/3; 11/3).</summary>
        private static readonly Point2D[] CellOfS0 =
        {
            new Point2D(315.0 / 38, 211.0 / 38), new Point2D(85.0 / 18, 58.0 / 9), new Point2D(10.0 / 3, 11.0 / 3),
            new Point2D(6, 1), new Point2D(26.0 / 3, 11.0 / 3),
        };

        [TestMethod]
        public void SitesAreNumberedByIncreasingDistance()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, VoronoiCellBuilder.SitesByDistance(S, 0));
            double[] d2 = Enumerable.Range(1, 7).Select(j => Polygons.SquaredNorm(S[j] - S[0])).ToArray();
            CollectionAssert.AreEqual(new double[] { 17, 18, 18, 20, 26, 29, 45 }, d2);
        }

        [TestMethod]
        public void CellOfS0VertexByVertex()
        {
            CellResult result = VoronoiCellBuilder.Compute(S, 0, R);
            CellAssert.AreEqual(CellOfS0, result.Polygon, Exact);

            // The same vertices rounded to three decimals, in the same order.
            Point2D[] rounded =
            {
                new Point2D(8.289, 5.553), new Point2D(4.722, 6.444), new Point2D(3.333, 3.667), new Point2D(6, 1),
                new Point2D(8.667, 3.667),
            };
            CellAssert.AreEqual(rounded, result.Polygon, Rounding);
            Assert.IsTrue(Polygons.IsConvexCounterclockwise(result.Polygon));
            Assert.AreEqual(24233.0 / 1368, result.Area, Exact);
        }

        [TestMethod]
        public void IterationByIteration()
        {
            CellResult result = VoronoiCellBuilder.Compute(S, 0, R, recordSteps: true);
            IReadOnlyList<CellStep> steps = result.Steps;
            Assert.AreEqual(7, steps.Count);

            // s1 to s5 cut the cell; r² is computed on the cell before each iteration.
            int[] sites = { 1, 2, 3, 4, 5 };
            double[] r2 = { 74, 65, 65, 3145.0 / 64, 901.0 / 50 };
            int[] vertices = { 4, 5, 4, 4, 5 };
            for (int t = 0; t < 5; t++)
            {
                string message = steps[t].ToString();
                Assert.AreEqual(sites[t], steps[t].Site, message);
                Assert.AreEqual(CellStepOutcome.Clipped, steps[t].Outcome, message);
                Assert.AreEqual(r2[t], steps[t].RadiusSquared, Exact, message);
                Assert.AreEqual(2, steps[t].EdgesCut, message);
                Assert.AreEqual(vertices[t], steps[t].After.Count, message);
            }

            // After s5, the cell has five vertices; the farthest from s0, (6;1), gives r² = 9, i.e. 4r² = 36.
            CellAssert.AreEqual(CellOfS0, steps[4].After, Exact);
            Assert.AreEqual(9, steps[5].RadiusSquared, Exact);

            // s6, at the squared distance 29 ≤ 36, is processed, but its bisector does not cut the cell.
            Assert.AreEqual(6, steps[5].Site);
            Assert.AreEqual(29.0, steps[5].SquaredDistance);
            Assert.AreEqual(CellStepOutcome.Unchanged, steps[5].Outcome);
            CellAssert.AreEqual(CellOfS0, steps[5].After, Exact);

            // s7, at the squared distance 45 > 36, ends the loop.
            Assert.AreEqual(7, steps[6].Site);
            Assert.AreEqual(45.0, steps[6].SquaredDistance);
            Assert.AreEqual(9, steps[6].RadiusSquared, Exact);
            Assert.AreEqual(CellStepOutcome.Stop, steps[6].Outcome);

            Assert.AreEqual(6, result.BisectorsExamined);
            Assert.AreEqual(7, result.SitesTested);
            Assert.AreEqual(7, result.StopSite);
            Assert.AreEqual(9, result.RadiusSquared, Exact);
            Assert.AreEqual(new Point2D(6, 1), result.Polygon[result.FarthestVertex]);
        }

        [TestMethod]
        public void BisectorOfS0AndS7MissesTheDisk()
        {
            // The bisector crosses R from (7.75;0) to (12.25;9); its point m closest to s0 is the midpoint of [s0 s7].
            CartesianLine h = CartesianLine.PerpendicularBisector(S[0], S[7]);
            Assert.AreEqual(0.0, h.Evaluate(new Point2D(7.75, 0)));
            Assert.AreEqual(0.0, h.Evaluate(new Point2D(12.25, 9)));
            var m = new Point2D(9, 2.5);
            Assert.AreEqual(m, 0.5 * (S[0] + S[7]));
            Assert.AreEqual(0.0, h.Evaluate(m));
            Assert.AreEqual(Math.Sqrt(45) / 2, Math.Sqrt(Polygons.SquaredNorm(m - S[0])), Exact);
            Assert.IsTrue(Math.Sqrt(45) / 2 > 3);

            // Every vertex of the cell is strictly on the side of s0.
            foreach (Point2D v in CellOfS0)
            {
                Assert.IsTrue(h.Evaluate(v) < 0);
            }
        }

        [TestMethod]
        public void WithoutPruningSameCell()
        {
            CellResult pruned = VoronoiCellBuilder.Compute(S, 0, R);
            CellResult all = VoronoiCellBuilder.ComputeWithoutPruning(S, 0, R);
            Assert.AreEqual(7, all.BisectorsExamined);
            Assert.AreEqual(-1, all.StopSite);
            CollectionAssert.AreEqual(pruned.Polygon, all.Polygon);
        }

        [TestMethod]
        public void WholeDiagram()
        {
            Point2D[][] cells = VoronoiCellBuilder.AllCells(S, R);
            CollectionAssert.AreEqual(new[] { 5, 4, 5, 5, 6, 6, 4, 4 }, cells.Select(c => c.Length).ToArray());

            double[] areas =
            {
                24233.0 / 1368, 450613.0 / 27360, 1511.0 / 144, 581.0 / 48, 10061.0 / 480, 6889.0 / 304, 2575.0 / 288,
                245.0 / 32,
            };
            for (int i = 0; i < S.Length; i++)
            {
                Assert.AreEqual(areas[i], Polygons.Area(cells[i]), 1e-11, $"area of the cell of s{i}");
                CellAssert.IsVoronoiCell(S, i, R, cells[i]);
            }
            Assert.AreEqual(R.Area, cells.Sum(c => Polygons.Area(c)), 1e-10);

            // Endpoints of edges of the diagram, rounded to three decimals.
            Point2D[] endpoints =
            {
                new Point2D(10.875, 9), new Point2D(3.7, 9), new Point2D(6, 0), new Point2D(6, 1),
                new Point2D(3.056, 3.611), new Point2D(1.25, 0), new Point2D(0, 4.375), new Point2D(10.5, 0),
                new Point2D(10.5, 2.75), new Point2D(13, 3.375),
            };
            foreach (Point2D p in endpoints)
            {
                Assert.IsTrue(cells.Any(c => c.Any(v => Math.Abs(v.X - p.X) <= Rounding
                    && Math.Abs(v.Y - p.Y) <= Rounding)), $"{p} is not a vertex of the diagram");
            }
        }
    }
}
