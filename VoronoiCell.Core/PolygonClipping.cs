using System;
using System.Collections.Generic;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Clipping of a convex polygon by a half-plane, the elementary operation of the Voronoi cell, and of the
    /// Sutherland–Hodgman algorithm when it is repeated for the sides of a convex window.
    /// </summary>
    /// <remarks>
    /// The vertices with f(q_k) ≤ 0 are kept; a side whose endpoints have values of strictly opposite signs crosses the
    /// line f = 0, and the crossing point q_k + λ(q_{k+1} − q_k), with λ = f_k/(f_k − f_{k+1}) ∈ ]0; 1[, is inserted. A
    /// single division per side actually cut, no square root, no normalization of (a; b): only the ratio of f_k and
    /// f_{k+1} matters. A vertex lying exactly on the line is copied once, and creates no crossing point. With
    /// (a, b, c) = (0, 0, 0), every f_k vanishes and the polygon is returned unchanged.
    /// </remarks>
    public static class PolygonClipping
    {
        /// <summary>
        /// Q ∩ {a x + b y + c ≤ 0}: a convex polygon of at most m + 1 vertices, in the same order as
        /// <paramref name="Q"/>, possibly empty.
        /// </summary>
        /// <param name="Q">Convex polygon Q[0:m−1]; it is not modified.</param>
        /// <param name="halfPlane">The line (a, b, c), whose side f ≤ 0 is kept.</param>
        public static Point2D[] ClipConvexPolygon(IReadOnlyList<Point2D> Q, CartesianLine halfPlane)
        {
            if (Q == null)
            {
                throw new ArgumentNullException(nameof(Q));
            }
            return Clip(Q, halfPlane, out _);
        }

        /// <summary>
        /// <see cref="ClipConvexPolygon"/>, and the number of sides cut, i.e. of divisions.
        /// </summary>
        internal static Point2D[] Clip(IReadOnlyList<Point2D> Q, CartesianLine halfPlane, out int edgesCut)
        {
            int m = Q.Count;
            var f = new double[m];
            for (int k = 0; k < m; k++)
            {
                f[k] = halfPlane.Evaluate(Q[k]);                        // side of each vertex
            }

            var result = new List<Point2D>(m + 1);                      // Q', at most one vertex more than Q
            edgesCut = 0;
            for (int k = 0; k < m; k++)
            {
                int l = (k + 1) % m;                                    // side [q_k q_l], cyclically
                if (f[k] <= 0)
                {
                    result.Add(Q[k]);                                   // vertex kept
                }
                if ((f[k] < 0 && f[l] > 0) || (f[k] > 0 && f[l] < 0))   // the side crosses the line
                {
                    double lambda = f[k] / (f[k] - f[l]);               // in ]0; 1[
                    result.Add(Q[k] + lambda * (Q[l] - Q[k]));          // crossing point
                    edgesCut++;
                }
            }
            return result.ToArray();
        }
    }
}
