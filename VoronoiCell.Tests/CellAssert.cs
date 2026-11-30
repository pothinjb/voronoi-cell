using System;
using System.Collections.Generic;
using VoronoiCell.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VoronoiCell.Tests
{
    /// <summary>Checks shared by the tests: polygons equal up to rounding, and the defining property of a cell.</summary>
    internal static class CellAssert
    {
        /// <summary>Same number of vertices, in the same order, each within <paramref name="tolerance"/>.</summary>
        public static void AreEqual(IReadOnlyList<Point2D> expected, IReadOnlyList<Point2D> actual, double tolerance,
            string message = "")
        {
            Assert.AreEqual(expected.Count, actual.Count, $"number of vertices {message}");
            for (int k = 0; k < expected.Count; k++)
            {
                Assert.AreEqual(expected[k].X, actual[k].X, tolerance, $"x of vertex {k} {message}");
                Assert.AreEqual(expected[k].Y, actual[k].Y, tolerance, $"y of vertex {k} {message}");
            }
        }

        /// <summary>
        /// The cell of S[i] is a convex counterclockwise polygon inside R, and each of its vertices is at least as close
        /// to S[i] as to any other site, up to <paramref name="relative"/> times the squared diagonal of R.
        /// </summary>
        public static void IsVoronoiCell(IReadOnlyList<Point2D> S, int i, Rectangle2D R, IReadOnlyList<Point2D> cell,
            double relative = 1e-9)
        {
            Assert.IsTrue(Polygons.IsConvexCounterclockwise(cell), $"cell of site {i} not convex counterclockwise");
            double eps = relative * R.Diagonal * R.Diagonal;
            double margin = relative * R.Diagonal;
            foreach (Point2D v in cell)
            {
                Assert.IsTrue(v.X >= R.X0 - margin && v.X <= R.X1 + margin && v.Y >= R.Y0 - margin && v.Y <= R.Y1 + margin,
                    $"vertex {v} of the cell of site {i} outside R");
                double di = Polygons.SquaredNorm(v - S[i]);
                for (int j = 0; j < S.Count; j++)
                {
                    double dj = Polygons.SquaredNorm(v - S[j]);
                    Assert.IsTrue(di <= dj + eps, $"vertex {v} of the cell of site {i} closer to site {j}");
                }
            }
        }

        /// <summary>Largest distance between the vertices of two polygons of the same size, compared in order.</summary>
        public static double MaxGap(IReadOnlyList<Point2D> a, IReadOnlyList<Point2D> b)
        {
            double gap = 0;
            for (int k = 0; k < a.Count; k++)
            {
                gap = Math.Max(gap, Math.Sqrt(Polygons.SquaredNorm(a[k] - b[k])));
            }
            return gap;
        }
    }
}
