using System;
using System.Globalization;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Point (or vector) of the plane with real coordinates: position of an antenna, of a fire station, of an
    /// inhabitant, or vertex of a cell.
    /// </summary>
    public readonly struct Point2D : IEquatable<Point2D>
    {
        /// <summary>Abscissa.</summary>
        public double X { get; }

        /// <summary>Ordinate.</summary>
        public double Y { get; }

        /// <summary>Creates the point (<paramref name="x"/>; <paramref name="y"/>).</summary>
        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>True if both coordinates are finite (neither infinite nor NaN).</summary>
        public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y);

        /// <summary>Vector from <paramref name="b"/> to <paramref name="a"/>.</summary>
        public static Point2D operator -(Point2D a, Point2D b) => new Point2D(a.X - b.X, a.Y - b.Y);

        /// <summary>Sum of a point and a vector, or of two vectors.</summary>
        public static Point2D operator +(Point2D a, Point2D b) => new Point2D(a.X + b.X, a.Y + b.Y);

        /// <summary>Vector <paramref name="a"/> scaled by <paramref name="k"/>.</summary>
        public static Point2D operator *(double k, Point2D a) => new Point2D(k * a.X, k * a.Y);

        /// <summary>Equality of both coordinates.</summary>
        public static bool operator ==(Point2D a, Point2D b) => a.Equals(b);

        /// <summary>Inequality of at least one coordinate.</summary>
        public static bool operator !=(Point2D a, Point2D b) => !a.Equals(b);

        /// <summary>Exact equality of both coordinates.</summary>
        public bool Equals(Point2D other) => X == other.X && Y == other.Y;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Point2D other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(X, Y);

        /// <summary>Formats the point as (x;y), for example <c>(6;4)</c>.</summary>
        public override string ToString() => string.Format(CultureInfo.InvariantCulture, "({0};{1})", X, Y);

        /// <summary>Formats the point with at most <paramref name="decimals"/> decimals, for example <c>(8.289;5.553)</c>.</summary>
        public string ToString(int decimals)
        {
            string format = "0." + new string('#', Math.Max(0, decimals));
            return "(" + X.ToString(format, CultureInfo.InvariantCulture) + ";"
                + Y.ToString(format, CultureInfo.InvariantCulture) + ")";
        }
    }
}
