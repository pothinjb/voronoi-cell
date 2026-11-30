using System;
using System.Collections.Generic;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Measures on a convex polygon given by its vertices in counterclockwise order: area, perimeter, farthest vertex,
    /// point location. They answer the questions asked about a cell: draw it, compute its area, count the population
    /// it contains.
    /// </summary>
    public static class Polygons
    {
        /// <summary>2D cross product u ⊙ v = u_x v_y − u_y v_x.</summary>
        public static double Cross(Point2D u, Point2D v) => u.X * v.Y - u.Y * v.X;

        /// <summary>Squared Euclidean norm ‖u‖².</summary>
        public static double SquaredNorm(Point2D u) => u.X * u.X + u.Y * u.Y;

        /// <summary>
        /// Signed area by the shoelace formula, half the sum of the cross products q_k ⊙ q_{k+1}: positive for a
        /// counterclockwise polygon, 0 for fewer than three vertices.
        /// </summary>
        public static double SignedArea(IReadOnlyList<Point2D> Q)
        {
            int m = Q.Count;
            if (m < 3)
            {
                return 0;
            }
            // Cross products of vectors from Q[0]: the same sum, with smaller terms far from the origin.
            double sum = 0;
            Point2D origin = Q[0];
            for (int k = 1; k < m - 1; k++)
            {
                sum += Cross(Q[k] - origin, Q[k + 1] - origin);
            }
            return sum / 2;
        }

        /// <summary>Area of the polygon, absolute value of <see cref="SignedArea"/>.</summary>
        public static double Area(IReadOnlyList<Point2D> Q) => Math.Abs(SignedArea(Q));

        /// <summary>Perimeter, sum of the lengths of the sides; 0 for fewer than two vertices.</summary>
        public static double Perimeter(IReadOnlyList<Point2D> Q)
        {
            int m = Q.Count;
            if (m < 2)
            {
                return 0;
            }
            double length = 0;
            for (int k = 0; k < m; k++)
            {
                length += Math.Sqrt(SquaredNorm(Q[(k + 1) % m] - Q[k]));
            }
            return length;
        }

        /// <summary>
        /// The vertex of <paramref name="Q"/> farthest from <paramref name="s"/>, the first one in case of a tie, and its
        /// squared distance r², the radius of the pruning disk of <see cref="VoronoiCellBuilder"/>; (−1, 0) for an empty
        /// polygon.
        /// </summary>
        public static (int Vertex, double SquaredDistance) FarthestVertex(IReadOnlyList<Point2D> Q, Point2D s)
        {
            int vertex = -1;
            double max = 0;
            for (int k = 0; k < Q.Count; k++)
            {
                double d2 = SquaredNorm(Q[k] - s);
                if (vertex < 0 || d2 > max)
                {
                    vertex = k;
                    max = d2;
                }
            }
            return (vertex, max);
        }

        /// <summary>
        /// True if <paramref name="p"/> lies in the convex polygon <paramref name="Q"/>, given counterclockwise, boundary
        /// included: p is on the left of, or on, every side, i.e. (q_{k+1} − q_k) ⊙ (p − q_k) ≥ 0 for every k. False for
        /// fewer than three vertices.
        /// </summary>
        public static bool ContainsConvex(IReadOnlyList<Point2D> Q, Point2D p)
        {
            int m = Q.Count;
            if (m < 3)
            {
                return false;
            }
            for (int k = 0; k < m; k++)
            {
                Point2D q = Q[k];
                if (Cross(Q[(k + 1) % m] - q, p - q) < 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Number of points of <paramref name="points"/> in the convex polygon <paramref name="Q"/> (<see cref="ContainsConvex"/>).</summary>
        public static int CountInside(IReadOnlyList<Point2D> Q, IReadOnlyList<Point2D> points)
        {
            if (Q.Count < 3)
            {
                return 0;
            }
            // Bounding box first: most inhabitants of a large territory are far from a given cell.
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            foreach (Point2D q in Q)
            {
                minX = Math.Min(minX, q.X);
                minY = Math.Min(minY, q.Y);
                maxX = Math.Max(maxX, q.X);
                maxY = Math.Max(maxY, q.Y);
            }
            int count = 0;
            foreach (Point2D p in points)
            {
                if (p.X >= minX && p.X <= maxX && p.Y >= minY && p.Y <= maxY && ContainsConvex(Q, p))
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// True if the polygon is convex and counterclockwise, up to rounding: every turn q_{k−1} q_k q_{k+1} has a cross
        /// product ≥ −<paramref name="tolerance"/>·‖q_k − q_{k−1}‖·‖q_{k+1} − q_k‖. True for fewer than three vertices.
        /// </summary>
        public static bool IsConvexCounterclockwise(IReadOnlyList<Point2D> Q, double tolerance = 1e-9)
        {
            int m = Q.Count;
            if (m < 3)
            {
                return true;
            }
            for (int k = 0; k < m; k++)
            {
                Point2D u = Q[k] - Q[(k + m - 1) % m], v = Q[(k + 1) % m] - Q[k];
                double scale = Math.Sqrt(SquaredNorm(u) * SquaredNorm(v));
                if (Cross(u, v) < -tolerance * scale)
                {
                    return false;
                }
            }
            return SignedArea(Q) >= 0;
        }
    }
}
