//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Graphics
{
    /// <summary>
    /// Additional primitives of <see cref="IXGraphicsCanvas"/>
    /// </summary>
    public static class XGraphicsCanvasExtension
    {
        /// <summary>
        /// Draws the point
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="point">Position of the point</param>
        /// <param name="style">Style of the point</param>
        public static void DrawPoint(this IXGraphicsCanvas canvas, Point point, PointStyle style)
            => canvas.DrawPoints(new Point[] { point }, style);

        /// <summary>
        /// Draws the line between 2 points
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="start">Start point</param>
        /// <param name="end">End point</param>
        /// <param name="style">Style of the line</param>
        public static void DrawLine(this IXGraphicsCanvas canvas, Point start, Point end, LineStyle style)
            => canvas.DrawPolyline(new Point[] { start, end }, style);

        /// <summary>
        /// Draws the polyline
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="points">Vertices of the polyline</param>
        /// <param name="style">Style of the line</param>
        public static void DrawPolyline(this IXGraphicsCanvas canvas, IReadOnlyList<Point> points, LineStyle style)
            => canvas.DrawPolylines(new IReadOnlyList<Point>[] { points }, style);

        /// <summary>
        /// Draws the flat region
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="corners">Corners of the convex region</param>
        /// <param name="style">Style of the surface</param>
        public static void DrawPolygon(this IXGraphicsCanvas canvas, IReadOnlyList<Point> corners, SurfaceStyle style)
        {
            if (corners == null)
            {
                throw new ArgumentNullException(nameof(corners));
            }

            if (corners.Count < 3)
            {
                throw new ArgumentException("Polygon must have at least 3 corners", nameof(corners));
            }

            var indices = new int[(corners.Count - 2) * 3];

            for (var i = 0; i < corners.Count - 2; i++)
            {
                indices[i * 3] = 0;
                indices[i * 3 + 1] = i + 1;
                indices[i * 3 + 2] = i + 2;
            }

            canvas.DrawMesh(new TriangleMesh(corners, indices), style);
        }

        /// <summary>
        /// Draws the edges of the box
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="box">Box</param>
        /// <param name="style">Style of the edges</param>
        public static void DrawBox(this IXGraphicsCanvas canvas, Box3D box, LineStyle style)
        {
            if (box == null)
            {
                throw new ArgumentNullException(nameof(box));
            }

            var leftBottomFront = box.GetLeftBottomFront();
            var rightBottomFront = box.GetRightBottomFront();
            var rightTopFront = box.GetRightTopFront();
            var leftTopFront = box.GetLeftTopFront();
            var leftBottomBack = box.GetLeftBottomBack();
            var rightBottomBack = box.GetRightBottomBack();
            var rightTopBack = box.GetRightTopBack();
            var leftTopBack = box.GetLeftTopBack();

            canvas.DrawPolylines(new IReadOnlyList<Point>[]
            {
                new Point[] { leftBottomFront, rightBottomFront, rightTopFront, leftTopFront, leftBottomFront },
                new Point[] { leftBottomBack, rightBottomBack, rightTopBack, leftTopBack, leftBottomBack },
                new Point[] { leftBottomFront, leftBottomBack },
                new Point[] { rightBottomFront, rightBottomBack },
                new Point[] { rightTopFront, rightTopBack },
                new Point[] { leftTopFront, leftTopBack }
            }, style);
        }
    }
}
