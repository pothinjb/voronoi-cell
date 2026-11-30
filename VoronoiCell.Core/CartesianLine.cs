using System.Globalization;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Cartesian line a x + b y + c = 0, or the half-plane {a x + b y + c ≤ 0} that it bounds; (0, 0, 0) is the error
    /// value of <see cref="PerpendicularBisector"/> for two equal points.
    /// </summary>
    public readonly struct CartesianLine
    {
        /// <summary>Creates the line a x + b y + c = 0.</summary>
        public CartesianLine(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }

        /// <summary>Coefficient of x.</summary>
        public double A { get; }

        /// <summary>Coefficient of y.</summary>
        public double B { get; }

        /// <summary>Constant term.</summary>
        public double C { get; }

        /// <summary>True for (0, 0, 0), which describes no line.</summary>
        public bool IsNone => A == 0 && B == 0;

        /// <summary>f(p) = a x + b y + c: negative on the side of the half-plane kept by the clipping, zero on the line.</summary>
        public double Evaluate(Point2D p) => A * p.X + B * p.Y + C;

        /// <summary>
        /// Perpendicular bisector of the segment [AB]: a = x_B − x_A, b = y_B − y_A,
        /// c = −(a (x_A + x_B) + b (y_A + y_B))/2, of normal B − A; (0, 0, 0) if A = B. For every point p,
        /// f(p) = (‖p − A‖² − ‖p − B‖²)/2: f(p) ≤ 0 if and only if p is at least as close to A as to B.
        /// </summary>
        public static CartesianLine PerpendicularBisector(Point2D A, Point2D B)
        {
            if (A == B)
            {
                return new CartesianLine(0, 0, 0);                      // error value: the bisector is not defined
            }
            double a = B.X - A.X;                                       // normal B − A
            double b = B.Y - A.Y;
            double c = -(a * (A.X + B.X) + b * (A.Y + B.Y)) / 2;        // the midpoint (A + B)/2 is on the line
            return new CartesianLine(a, b, c);
        }

        /// <summary>For example <c>(1, 4, -30.5)</c>.</summary>
        public override string ToString() =>
            string.Format(CultureInfo.InvariantCulture, "({0:0.###}, {1:0.###}, {2:0.###})", A, B, C);
    }
}
