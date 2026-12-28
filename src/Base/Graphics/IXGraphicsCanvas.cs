//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Collections.Generic;
using Xarial.XCad.Documents;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Graphics
{
    /// <summary>
    /// Canvas to draw the primitives in the model view
    /// </summary>
    /// <remarks>All coordinates are in meters in the coordinate system of the model.
    /// See <see cref="XGraphicsCanvasExtension"/> for additional primitives</remarks>
    public interface IXGraphicsCanvas
    {
        /// <summary>
        /// View where the primitives are drawn
        /// </summary>
        IXModelView View { get; }

        /// <summary>
        /// Draws the points
        /// </summary>
        /// <param name="points">Positions of the points</param>
        /// <param name="style">Style of the points</param>
        void DrawPoints(IReadOnlyList<Point> points, PointStyle style);

        /// <summary>
        /// Draws the polylines
        /// </summary>
        /// <param name="polylines">Vertices of each polyline</param>
        /// <param name="style">Style of the lines</param>
        /// <remarks>Drawing many polylines of the same style at once is faster than drawing each of them separately</remarks>
        void DrawPolylines(IReadOnlyList<IReadOnlyList<Point>> polylines, LineStyle style);

        /// <summary>
        /// Draws the line with the arrow at the end point
        /// </summary>
        /// <param name="start">Start point</param>
        /// <param name="end">End point (tip of the arrow)</param>
        /// <param name="style">Style of the line</param>
        /// <remarks>Size of the arrow does not depend on the zoom of the view</remarks>
        void DrawArrow(Point start, Point end, LineStyle style);

        /// <summary>
        /// Draws the mesh
        /// </summary>
        /// <param name="mesh">Mesh</param>
        /// <param name="style">Style of the surface</param>
        /// <remarks>Triangles are flat if the normals are not defined in the mesh.
        /// Draw the same instance of the mesh every time instead of creating the new one, so the data prepared for drawing is reused</remarks>
        void DrawMesh(TriangleMesh mesh, SurfaceStyle style);
    }
}
