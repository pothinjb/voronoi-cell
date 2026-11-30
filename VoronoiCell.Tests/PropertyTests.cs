using System;
using System.Collections.Generic;
using System.Linq;
using VoronoiCell.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VoronoiCell.Tests
{
    /// <summary>
    /// Properties of the cells on generated configurations: definition of the cell, same result with and without
    /// pruning, cells covering R, population counted with the cell or by the closest site, special cases.
    /// </summary>
    [TestClass]
    public class PropertyTests
    {
        private static readonly Rectangle2D R = Sites.Territory;

        private static IEnumerable<(string Name, Point2D[] Sites)> Configurations(int n)
        {
            yield return ("uniform", Sites.Uniform(n, 11, R));
            yield return ("towns", Sites.Towns(n, 12, R));
            yield return ("grid", Sites.JitteredGrid(n, 13, R));
            yield return ("circle", Sites.Circle(n, R));
        }

        [TestMethod]
        public void CellsSatisfyTheDefinition()
        {
            foreach ((string name, Point2D[] S) in Configurations(300))
            {
                for (int i = 0; i < S.Length; i += 7)
                {
                    CellResult result = VoronoiCellBuilder.Compute(S, i, R);
                    CellAssert.IsVoronoiCell(S, i, R, result.Polygon);
                    Assert.IsTrue(Polygons.ContainsConvex(result.Polygon, S[i]), $"{name}: s{i} outside its cell");
                }
            }
        }

        [TestMethod]
        public void PruningDoesNotChangeTheCell()
        {
            foreach ((string name, Point2D[] S) in Configurations(400))
            {
                for (int i = 0; i < S.Length; i += 5)
                {
                    CellResult pruned = VoronoiCellBuilder.Compute(S, i, R);
                    CellResult all = VoronoiCellBuilder.ComputeWithoutPruning(S, i, R);
                    CellAssert.AreEqual(all.Polygon, pruned.Polygon, 1e-12 * R.Diagonal, $"{name}, site {i}");
                    Assert.AreEqual(S.Length - 1, all.BisectorsExamined);
                    Assert.IsTrue(pruned.BisectorsExamined <= all.BisectorsExamined);
                    if (pruned.StopSite >= 0)
                    {
                        // The stopping site satisfies ‖S[j] − S[i]‖² > 4r² for the final cell, and is the first one to.
                        double d2 = Polygons.SquaredNorm(S[pruned.StopSite] - S[i]);
                        Assert.IsTrue(d2 > 4 * pruned.RadiusSquared, $"{name}, site {i}");
                        Assert.AreEqual(pruned.StopSite, pruned.Order[pruned.BisectorsExamined]);
                    }
                }
            }
        }

        [TestMethod]
        public void CellsCoverTheRectangle()
        {
            foreach ((string name, Point2D[] S) in Configurations(500))
            {
                Point2D[][] cells = VoronoiCellBuilder.AllCells(S, R);
                // Computed independently, neighboring cells do not share exactly their vertices: their areas add up
                // to that of R only up to rounding.
                Assert.AreEqual(R.Area, cells.Sum(c => Polygons.Area(c)), 1e-9 * R.Area, name);

                // Every point of R lies in the cell of its closest site.
                var random = new Random(3);
                for (int trial = 0; trial < 2000; trial++)
                {
                    var p = new Point2D(R.X0 + R.Width * random.NextDouble(), R.Y0 + R.Height * random.NextDouble());
                    int nearest = VoronoiCellBuilder.NearestSite(S, p);
                    Assert.IsTrue(Polygons.ContainsConvex(cells[nearest], p), $"{name}: {p} outside the cell of s{nearest}");
                }
            }
        }

        [TestMethod]
        public void PopulationOfACell()
        {
            Point2D[] people = Sites.Population(20000, 5, R);
            foreach ((string name, Point2D[] S) in Configurations(200))
            {
                int total = 0;
                for (int i = 0; i < S.Length; i++)
                {
                    Point2D[] cell = VoronoiCellBuilder.Compute(S, i, R).Polygon;
                    int inside = Polygons.CountInside(cell, people);
                    Assert.AreEqual(inside, VoronoiCellBuilder.CountServed(S, i, people), $"{name}, site {i}");
                    total += inside;
                }
                // Random real coordinates: no inhabitant lies on the boundary of two cells.
                Assert.AreEqual(people.Length, total, name);
            }
        }

        [TestMethod]
        public void DuplicateSiteLeavesTheCellUnchanged()
        {
            Point2D[] S = Sites.Uniform(100, 21, R);
            Point2D[] withDuplicate = S.Append(S[42]).ToArray();
            CellResult result = VoronoiCellBuilder.Compute(withDuplicate, 42, R, recordSteps: true);

            // The duplicate, at distance 0, comes first; its bisector (0, 0, 0) changes nothing.
            Assert.AreEqual(100, result.Steps[0].Site);
            Assert.IsTrue(result.Steps[0].Bisector.IsNone);
            Assert.AreEqual(CellStepOutcome.Unchanged, result.Steps[0].Outcome);
            CollectionAssert.AreEqual(VoronoiCellBuilder.Compute(S, 42, R).Polygon, result.Polygon);
            CollectionAssert.AreEqual(result.Polygon, VoronoiCellBuilder.Compute(withDuplicate, 100, R).Polygon);
        }

        [TestMethod]
        public void SpecialCases()
        {
            var square = new Rectangle2D(0, 10, 0, 10);

            // A single site: its cell is R, without any bisector.
            CellResult single = VoronoiCellBuilder.Compute(new[] { new Point2D(3, 3) }, 0, square);
            CollectionAssert.AreEqual(square.Corners(), single.Polygon);
            Assert.AreEqual(0, single.BisectorsExamined);

            // A site outside R: its cell may still meet R ...
            Point2D[] S = { new Point2D(-1, 5), new Point2D(8, 5) };
            CellResult outside = VoronoiCellBuilder.Compute(S, 0, square);
            CellAssert.AreEqual(new[] { new Point2D(0, 0), new Point2D(3.5, 0), new Point2D(3.5, 10), new Point2D(0, 10) },
                outside.Polygon, 1e-12);

            // ... or not: the cell is then empty.
            S = new[] { new Point2D(-5, 5), new Point2D(2, 5), new Point2D(9, 9) };
            CellResult empty = VoronoiCellBuilder.Compute(S, 0, square);
            Assert.AreEqual(0, empty.Polygon.Length);
            Assert.AreEqual(1, empty.BisectorsExamined);                // the loop ends once the cell is empty
            Assert.AreEqual(0.0, empty.Area);

            // Collinear sites: the cells are vertical bands.
            S = new[] { new Point2D(1, 5), new Point2D(5, 5), new Point2D(9, 5) };
            CellAssert.AreEqual(new[] { new Point2D(3, 0), new Point2D(7, 0), new Point2D(7, 10), new Point2D(3, 10) },
                VoronoiCellBuilder.Compute(S, 1, square).Polygon, 1e-12);
        }

        [TestMethod]
        public void InvalidArguments()
        {
            Point2D[] S = Sites.Sample();
            Rectangle2D R0 = Sites.SampleRectangle;
            Assert.ThrowsException<ArgumentNullException>(() => VoronoiCellBuilder.Compute(null, 0, R0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => VoronoiCellBuilder.Compute(S, 8, R0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => VoronoiCellBuilder.Compute(S, -1, R0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                VoronoiCellBuilder.Compute(S, 0, new Rectangle2D(0, 0, 0, 9)));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                VoronoiCellBuilder.Compute(new[] { new Point2D(double.NaN, 0) }, 0, R0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                VoronoiCellBuilder.Compute(new[] { new Point2D(1e76, 0) }, 0, R0));
        }
    }
}
