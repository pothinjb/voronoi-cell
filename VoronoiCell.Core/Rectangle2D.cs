using System;
using System.Globalization;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Rectangle R = [x0; x1] × [y0; y1] with sides parallel to the axes: the area of study, for example the territory
    /// covered by a map.
    /// </summary>
    public readonly struct Rectangle2D
    {
        /// <summary>Creates the rectangle [<paramref name="x0"/>; <paramref name="x1"/>] × [<paramref name="y0"/>; <paramref name="y1"/>].</summary>
        public Rectangle2D(double x0, double x1, double y0, double y1)
        {
            X0 = x0;
            X1 = x1;
            Y0 = y0;
            Y1 = y1;
        }

        /// <summary>Smallest abscissa.</summary>
        public double X0 { get; }

        /// <summary>Largest abscissa.</summary>
        public double X1 { get; }

        /// <summary>Smallest ordinate.</summary>
        public double Y0 { get; }

        /// <summary>Largest ordinate.</summary>
        public double Y1 { get; }

        /// <summary>Width x1 − x0.</summary>
        public double Width => X1 - X0;

        /// <summary>Height y1 − y0.</summary>
        public double Height => Y1 - Y0;

        /// <summary>Area (x1 − x0)(y1 − y0).</summary>
        public double Area => Width * Height;

        /// <summary>Length of the diagonal.</summary>
        public double Diagonal => Math.Sqrt(Width * Width + Height * Height);

        /// <summary>Center of the rectangle.</summary>
        public Point2D Center => new Point2D((X0 + X1) / 2, (Y0 + Y1) / 2);

        /// <summary>True if x0 &lt; x1 and y0 &lt; y1, with finite bounds.</summary>
        public bool IsValid => double.IsFinite(X0) && double.IsFinite(X1) && double.IsFinite(Y0) && double.IsFinite(Y1)
            && X0 < X1 && Y0 < Y1;

        /// <summary>
        /// The four corners in counterclockwise order, starting from (x0; y0): ((x0; y0), (x1; y0), (x1; y1), (x0; y1)),
        /// the initial cell of <see cref="VoronoiCellBuilder"/>.
        /// </summary>
        public Point2D[] Corners() => new[]
        {
            new Point2D(X0, Y0), new Point2D(X1, Y0), new Point2D(X1, Y1), new Point2D(X0, Y1),
        };

        /// <summary>True if <paramref name="p"/> lies in the rectangle, boundary included.</summary>
        public bool Contains(Point2D p) => p.X >= X0 && p.X <= X1 && p.Y >= Y0 && p.Y <= Y1;

        /// <summary>For example <c>[0;13] × [0;9]</c>.</summary>
        public override string ToString() =>
            string.Format(CultureInfo.InvariantCulture, "[{0};{1}] × [{2};{3}]", X0, X1, Y0, Y1);
    }
}
