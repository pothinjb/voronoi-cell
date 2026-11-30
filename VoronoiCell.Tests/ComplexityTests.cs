using System;
using System.Linq;
using VoronoiCell.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VoronoiCell.Tests
{
    /// <summary>
    /// The cost of the pruning: on uniform sites, it stops the loop after about a dozen bisectors whatever n; for a site
    /// surrounded by the others on a circle, it eliminates nothing and the cell grows to n − 1 vertices.
    /// </summary>
    [TestClass]
    public class ComplexityTests
    {
        private static readonly Rectangle2D R = Sites.Territory;

        public TestContext TestContext { get; set; }

        [TestMethod]
        public void PruningStopsEarlyOnUniformSites()
        {
            foreach (int n in new[] { 1000, 10000, 100000 })
            {
                Point2D[] S = Sites.Uniform(n, 4, R);
                var random = new Random(9);
                int[] chosen = Enumerable.Range(0, n >= 100000 ? 40 : 200).Select(_ => random.Next(n)).ToArray();
                CellResult[] results = chosen.Select(i => VoronoiCellBuilder.Compute(S, i, R)).ToArray();
                double meanExamined = results.Average(r => r.BisectorsExamined);
                int maxExamined = results.Max(r => r.BisectorsExamined);
                double meanSides = results.Average(r => r.Polygon.Length);
                TestContext.WriteLine($"n = {n}: bisectors examined {meanExamined:0.0} on average, at most {maxExamined}; "
                    + $"{meanSides:0.00} vertices on average");

                Assert.IsTrue(meanExamined < 40, $"n = {n}: {meanExamined:0.0} bisectors on average");
                Assert.IsTrue(maxExamined < 120, $"n = {n}: up to {maxExamined} bisectors");
                Assert.IsTrue(meanSides < 7, $"n = {n}: {meanSides:0.00} vertices on average");
            }
        }

        [TestMethod]
        public void CircleIsTheWorstCase()
        {
            foreach (int n in new[] { 4, 13, 101, 1001 })
            {
                Point2D[] S = Sites.Circle(n, R);
                CellResult result = VoronoiCellBuilder.Compute(S, 0, R);
                Assert.AreEqual(n - 1, result.BisectorsExamined, $"n = {n}");
                Assert.AreEqual(-1, result.StopSite, $"n = {n}");
                Assert.AreEqual(n - 1, result.Polygon.Length, $"n = {n}");

                // Regular polygon with n − 1 sides: vertices at ρ/(2 cos(π/(n − 1))) from the center.
                double rho = 0.4 * Math.Min(R.Width, R.Height);
                double expected = rho / (2 * Math.Cos(Math.PI / (n - 1)));
                foreach (Point2D v in result.Polygon)
                {
                    Assert.AreEqual(expected, Math.Sqrt(Polygons.SquaredNorm(v - S[0])), 1e-9 * rho, $"n = {n}");
                }
                Assert.IsTrue(4 * result.RadiusSquared > rho * rho);
            }
        }

        [TestMethod]
        public void CircleCostIsQuadratic()
        {
            // Sum of the numbers of vertices over the iterations, about n²/2 for the disk and as many for the clipping.
            CellResult small = VoronoiCellBuilder.Compute(Sites.Circle(1001, R), 0, R);
            CellResult large = VoronoiCellBuilder.Compute(Sites.Circle(2001, R), 0, R);
            double ratio = (double)large.VertexEvaluations / small.VertexEvaluations;
            TestContext.WriteLine($"vertex evaluations: {small.VertexEvaluations} for n = 1001, "
                + $"{large.VertexEvaluations} for n = 2001, ratio {ratio:0.00}");
            Assert.IsTrue(ratio > 3.5 && ratio < 4.5, $"ratio {ratio:0.00}");
        }
    }
}
