using System;
using System.Linq;
using VoronoiCell.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VoronoiCell.Tests
{
    /// <summary>
    /// The bisector and the clipping of a convex polygon by a half-plane, with their special cases: equal points,
    /// vertex on the line, polygon kept whole or removed, line (0, 0, 0).
    /// </summary>
    [TestClass]
    public class ClippingTests
    {
        private static readonly Point2D[] Square =
        {
            new Point2D(0, 0), new Point2D(2, 0), new Point2D(2, 2), new Point2D(0, 2),
        };

        [TestMethod]
        public void BisectorCoefficients()
        {
            // a = x_B − x_A, b = y_B − y_A, c = −(a (x_A + x_B) + b (y_A + y_B))/2.
            CartesianLine h = CartesianLine.PerpendicularBisector(new Point2D(6, 4), new Point2D(7, 8));
            Assert.AreEqual(1.0, h.A);
            Assert.AreEqual(4.0, h.B);
            Assert.AreEqual(-30.5, h.C);
        }

        [TestMethod]
        public void BisectorSignIsHalfDifferenceOfSquaredDistances()
        {
            // f(p) = (‖p − A‖² − ‖p − B‖²)/2, exact on small integers.
            var random = new Random(1);
            for (int trial = 0; trial < 1000; trial++)
            {
                var A = new Point2D(random.Next(-50, 51), random.Next(-50, 51));
                var B = new Point2D(random.Next(-50, 51), random.Next(-50, 51));
                var p = new Point2D(random.Next(-50, 51), random.Next(-50, 51));
                CartesianLine h = CartesianLine.PerpendicularBisector(A, B);
                double expected = (Polygons.SquaredNorm(p - A) - Polygons.SquaredNorm(p - B)) / 2;
                Assert.AreEqual(expected, h.Evaluate(p), $"A = {A}, B = {B}, p = {p}");
            }
        }

        [TestMethod]
        public void BisectorOfEqualPointsIsNone()
        {
            CartesianLine h = CartesianLine.PerpendicularBisector(new Point2D(3, 1), new Point2D(3, 1));
            Assert.IsTrue(h.IsNone);
            Assert.AreEqual(0.0, h.C);
        }

        [TestMethod]
        public void HalfOfTheSquare()
        {
            // x − 1 ≤ 0: two sides cut at their middle (λ = 1/2), in the order of the polygon.
            Point2D[] Q = PolygonClipping.ClipConvexPolygon(Square, new CartesianLine(1, 0, -1));
            CollectionAssert.AreEqual(new[] { new Point2D(0, 0), new Point2D(1, 0), new Point2D(1, 2), new Point2D(0, 2) }, Q);
        }

        [TestMethod]
        public void VertexOnTheLineCopiedOnce()
        {
            // x − 2 ≤ 0: the side (2;0)–(2;2) lies on the line; nothing is inserted.
            Point2D[] Q = PolygonClipping.ClipConvexPolygon(Square, new CartesianLine(1, 0, -2));
            CollectionAssert.AreEqual(Square, Q);

            // x + y − 2 ≤ 0 goes through (2;0) and (0;2): a triangle, without crossing point.
            Q = PolygonClipping.ClipConvexPolygon(Square, new CartesianLine(1, 1, -2));
            CollectionAssert.AreEqual(new[] { new Point2D(0, 0), new Point2D(2, 0), new Point2D(0, 2) }, Q);
        }

        [TestMethod]
        public void WholeOrNothing()
        {
            CollectionAssert.AreEqual(Square, PolygonClipping.ClipConvexPolygon(Square, new CartesianLine(1, 0, -5)));
            Assert.AreEqual(0, PolygonClipping.ClipConvexPolygon(Square, new CartesianLine(1, 0, 1)).Length);
            Assert.AreEqual(0, PolygonClipping.ClipConvexPolygon(Array.Empty<Point2D>(), new CartesianLine(1, 0, 1)).Length);
        }

        [TestMethod]
        public void NoneLineLeavesThePolygonUnchanged()
        {
            // A duplicate site gives the bisector (0, 0, 0): every f_k vanishes.
            CollectionAssert.AreEqual(Square, PolygonClipping.ClipConvexPolygon(Square, new CartesianLine(0, 0, 0)));
        }

        [TestMethod]
        public void NormalizationIsUseless()
        {
            // Only the ratio f_k/(f_k − f_{k+1}) matters: (a, b, c) and (4a, 4b, 4c) give the same points, bit for bit.
            var line = new CartesianLine(0.3, -1.7, 0.9);
            var scaled = new CartesianLine(4 * line.A, 4 * line.B, 4 * line.C);
            CollectionAssert.AreEqual(PolygonClipping.ClipConvexPolygon(Square, line),
                PolygonClipping.ClipConvexPolygon(Square, scaled));
        }

        [TestMethod]
        public void RandomConvexPolygonsAndLines()
        {
            var random = new Random(7);
            for (int trial = 0; trial < 2000; trial++)
            {
                int m = random.Next(3, 20);
                double radius = 1 + 10 * random.NextDouble(), phase = random.NextDouble();
                var center = new Point2D(100 * random.NextDouble() - 50, 100 * random.NextDouble() - 50);
                Point2D[] Q = Enumerable.Range(0, m)
                    .Select(k => center + radius * new Point2D(Math.Cos(2 * Math.PI * (k + phase) / m),
                                                               Math.Sin(2 * Math.PI * (k + phase) / m)))
                    .ToArray();
                double angle = 2 * Math.PI * random.NextDouble();
                var through = center + (2 * radius * (random.NextDouble() - 0.5)) * new Point2D(1, 0);
                var normal = new Point2D(Math.Cos(angle), Math.Sin(angle));
                var line = new CartesianLine(normal.X, normal.Y, -(normal.X * through.X + normal.Y * through.Y));
                var opposite = new CartesianLine(-line.A, -line.B, -line.C);

                Point2D[] kept = PolygonClipping.ClipConvexPolygon(Q, line);
                Point2D[] removed = PolygonClipping.ClipConvexPolygon(Q, opposite);
                string message = $"trial {trial}";
                Assert.IsTrue(kept.Length <= m + 1, message);
                Assert.IsTrue(Polygons.IsConvexCounterclockwise(kept), message);
                foreach (Point2D p in kept)
                {
                    Assert.IsTrue(line.Evaluate(p) <= 1e-12 * radius, message);    // crossing points on the line
                }
                // The two halves share the crossing points and cover the polygon.
                Assert.AreEqual(Polygons.Area(Q), Polygons.Area(kept) + Polygons.Area(removed), 1e-11 * radius * radius,
                    message);
            }
        }
    }
}
