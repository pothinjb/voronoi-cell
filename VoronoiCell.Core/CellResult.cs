using System.Collections.Generic;

namespace VoronoiCell.Core
{
    /// <summary>Cell V(S[i]) ∩ R returned by <see cref="VoronoiCellBuilder"/>, and the cost of the computation.</summary>
    public sealed class CellResult
    {
        internal CellResult(int site, Point2D sitePoint, Point2D[] polygon, int[] order, int sitesTested,
            int bisectorsExamined, int stopSite, long vertexEvaluations, long edgesCut, int maxVertices,
            IReadOnlyList<CellStep> steps)
        {
            Site = site;
            SitePoint = sitePoint;
            Polygon = polygon;
            Order = order;
            SitesTested = sitesTested;
            BisectorsExamined = bisectorsExamined;
            StopSite = stopSite;
            VertexEvaluations = vertexEvaluations;
            EdgesCut = edgesCut;
            MaxVertices = maxVertices;
            Steps = steps;
            (FarthestVertex, RadiusSquared) = Polygons.FarthestVertex(polygon, sitePoint);
        }

        /// <summary>Index i of the site.</summary>
        public int Site { get; }

        /// <summary>The site S[i] itself.</summary>
        public Point2D SitePoint { get; }

        /// <summary>
        /// Vertices of the convex polygon V(S[i]) ∩ R, counterclockwise. Empty if the cell does not meet R, which
        /// requires S[i] outside R.
        /// </summary>
        public Point2D[] Polygon { get; }

        /// <summary>The indices j ≠ i by increasing distance to S[i], ties by increasing index.</summary>
        public int[] Order { get; }

        /// <summary>Number of sites compared with 4r²: <see cref="BisectorsExamined"/>, plus 1 if the loop stopped.</summary>
        public int SitesTested { get; }

        /// <summary>Number of bisectors computed and clippings made, at most n − 1.</summary>
        public int BisectorsExamined { get; }

        /// <summary>The site j whose test ‖S[j] − S[i]‖² &gt; 4r² ended the loop, or −1 if every site was examined.</summary>
        public int StopSite { get; }

        /// <summary>
        /// Number of distances ‖Q[k] − S[i]‖² (for r²) and of values f[k] (in <see cref="PolygonClipping"/>) computed:
        /// the sum of the numbers of vertices m of the successive cells, counted once for each of the two.
        /// </summary>
        public long VertexEvaluations { get; }

        /// <summary>Number of sides cut, i.e. of divisions in <see cref="PolygonClipping"/>.</summary>
        public long EdgesCut { get; }

        /// <summary>Largest number of vertices of the cell during the computation, rectangle included (4).</summary>
        public int MaxVertices { get; }

        /// <summary>The iterations of the loop, or null if they were not recorded.</summary>
        public IReadOnlyList<CellStep> Steps { get; }

        /// <summary>Index in <see cref="Polygon"/> of the vertex farthest from S[i], or −1 for an empty cell.</summary>
        public int FarthestVertex { get; }

        /// <summary>r² for the final cell: the squared radius of the smallest disk centered on S[i] that contains it.</summary>
        public double RadiusSquared { get; }

        /// <summary>Area of the cell.</summary>
        public double Area => Polygons.Area(Polygon);
    }
}
