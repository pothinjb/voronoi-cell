using System;

namespace VoronoiCell.Core
{
    /// <summary>
    /// Sets of sites: a small sample, configurations of antennas (spread over a territory, around towns, regular
    /// network), the worst case of the pruning (site surrounded by the others on a circle), and the inhabitants of the
    /// territory.
    /// </summary>
    public static class Sites
    {
        /// <summary>Area of study R = [0;13] × [0;9] of <see cref="Sample"/>.</summary>
        public static Rectangle2D SampleRectangle => new Rectangle2D(0, 13, 0, 9);

        /// <summary>
        /// 8 sample sites, s_1 to s_7 numbered by increasing distance to s_0 = (6;4): squared distances 17, 18, 18, 20,
        /// 26, 29 and 45. The cell of s_0 in <see cref="SampleRectangle"/> has five vertices; the loop examines six
        /// bisectors, one of which (s_6) leaves the cell unchanged, and stops at s_7.
        /// </summary>
        public static Point2D[] Sample() => new[]
        {
            new Point2D(6, 4), new Point2D(7, 8), new Point2D(3, 1), new Point2D(9, 1),
            new Point2D(2, 6), new Point2D(11, 5), new Point2D(1, 2), new Point2D(12, 1),
        };

        /// <summary>
        /// Default area of the generated configurations: a territory of 40 km × 30 km, the unit being the kilometer.
        /// </summary>
        public static Rectangle2D Territory => new Rectangle2D(0, 40, 0, 30);

        /// <summary>n antennas drawn uniformly in <paramref name="R"/>.</summary>
        public static Point2D[] Uniform(int n, int seed, Rectangle2D R)
        {
            CheckCount(n);
            var random = new Random(seed);
            var S = new Point2D[n];
            for (int j = 0; j < S.Length; j++)
            {
                S[j] = new Point2D(R.X0 + R.Width * random.NextDouble(), R.Y0 + R.Height * random.NextDouble());
            }
            return S;
        }

        /// <summary>
        /// Sites gathered around towns: about one town per 25 sites, placed uniformly, and around each of them sites at a
        /// Gaussian distance of standard deviation 3 % of the diagonal of <paramref name="R"/>, kept inside R. The cells
        /// are small in the towns and large in the countryside.
        /// </summary>
        public static Point2D[] Towns(int n, int seed, Rectangle2D R)
        {
            CheckCount(n);
            var random = new Random(seed);
            int townCount = Math.Max(1, (n + 12) / 25);
            var towns = new Point2D[townCount];
            for (int t = 0; t < townCount; t++)
            {
                towns[t] = new Point2D(R.X0 + R.Width * (0.1 + 0.8 * random.NextDouble()),
                                       R.Y0 + R.Height * (0.1 + 0.8 * random.NextDouble()));
            }
            double sigma = 0.03 * R.Diagonal;
            var S = new Point2D[n];
            for (int j = 0; j < S.Length; j++)
            {
                Point2D town = towns[random.Next(townCount)];
                Point2D p;
                do
                {
                    p = new Point2D(town.X + sigma * Gaussian(random), town.Y + sigma * Gaussian(random));
                }
                while (!R.Contains(p));
                S[j] = p;
            }
            return S;
        }

        /// <summary>
        /// A regular network: the nodes of a grid of about n cells with the proportions of <paramref name="R"/>, each moved
        /// at random by up to 30 % of the step in each direction; exactly n sites, the last row being incomplete if needed.
        /// </summary>
        public static Point2D[] JitteredGrid(int n, int seed, Rectangle2D R)
        {
            CheckCount(n);
            var random = new Random(seed);
            int columns = Math.Max(1, (int)Math.Round(Math.Sqrt(n * R.Width / R.Height)));
            int rows = (n + columns - 1) / columns;
            double dx = R.Width / columns, dy = R.Height / rows;
            var S = new Point2D[n];
            for (int j = 0; j < S.Length; j++)
            {
                int column = j % columns, row = j / columns;
                S[j] = new Point2D(R.X0 + (column + 0.5 + 0.6 * (random.NextDouble() - 0.5)) * dx,
                                   R.Y0 + (row + 0.5 + 0.6 * (random.NextDouble() - 0.5)) * dy);
            }
            return S;
        }

        /// <summary>
        /// Worst case of the pruning: S[0] at the center of <paramref name="R"/>, the n − 1 other sites evenly spaced on
        /// a circle of radius ρ = 40 % of the smaller side around it. The cell of S[0] is a regular polygon with n − 1 sides, whose vertices are at the distance
        /// ρ/(2 cos(π/(n − 1))) &gt; ρ/2 from the center: the test ‖S[j] − S[0]‖² = ρ² &gt; 4r² never succeeds, every
        /// bisector is examined and the cell grows to n − 1 vertices: a cost in Θ(n²).
        /// </summary>
        public static Point2D[] Circle(int n, Rectangle2D R)
        {
            CheckCount(n);
            var S = new Point2D[n];
            Point2D center = R.Center;
            double rho = 0.4 * Math.Min(R.Width, R.Height);
            S[0] = center;
            for (int j = 1; j < n; j++)
            {
                double angle = 2 * Math.PI * (j - 1) / (n - 1);
                S[j] = new Point2D(center.X + rho * Math.Cos(angle), center.Y + rho * Math.Sin(angle));
            }
            return S;
        }

        /// <summary>
        /// Inhabitants of the territory: 75 % in towns (Gaussian clusters of standard deviation 2 % to 5 % of the
        /// diagonal around 8 centers), 25 % spread uniformly over the countryside, all inside <paramref name="R"/>. With
        /// the same seed, the first towns are those of <see cref="Towns"/>: the antennas are where people live.
        /// </summary>
        public static Point2D[] Population(int count, int seed, Rectangle2D R)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "The population cannot be negative.");
            }
            var random = new Random(seed);
            const int townCount = 8;
            var towns = new Point2D[townCount];
            var spreads = new double[townCount];
            for (int t = 0; t < townCount; t++)                         // same draws as in Towns
            {
                towns[t] = new Point2D(R.X0 + R.Width * (0.1 + 0.8 * random.NextDouble()),
                                       R.Y0 + R.Height * (0.1 + 0.8 * random.NextDouble()));
            }
            for (int t = 0; t < townCount; t++)
            {
                spreads[t] = (0.02 + 0.03 * random.NextDouble()) * R.Diagonal;
            }
            var people = new Point2D[count];
            for (int k = 0; k < people.Length; k++)
            {
                Point2D p;
                if (random.NextDouble() < 0.25)
                {
                    p = new Point2D(R.X0 + R.Width * random.NextDouble(), R.Y0 + R.Height * random.NextDouble());
                }
                else
                {
                    int t = random.Next(townCount);
                    do
                    {
                        p = new Point2D(towns[t].X + spreads[t] * Gaussian(random), towns[t].Y + spreads[t] * Gaussian(random));
                    }
                    while (!R.Contains(p));
                }
                people[k] = p;
            }
            return people;
        }

        /// <summary>Standard normal variable, by the Box–Muller transform.</summary>
        private static double Gaussian(Random random)
        {
            double u = 1 - random.NextDouble();                         // in ]0; 1]: the logarithm is finite
            return Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * random.NextDouble());
        }

        private static void CheckCount(int n)
        {
            if (n < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(n), n, "At least one site is needed.");
            }
        }
    }
}
