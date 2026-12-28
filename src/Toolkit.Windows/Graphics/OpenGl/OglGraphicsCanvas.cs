//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Xarial.XCad.Documents;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Canvas which stores the primitives to draw them in OpenGL
    /// </summary>
    /// <remarks>Primitives can be stored without the OpenGL context. Use <see cref="OglCanvasPresenter"/> to create the canvas and to draw it in the current context</remarks>
    public class OglGraphicsCanvas : IXGraphicsCanvas
    {
        /// <inheritdoc/>
        public IXModelView View { get; }

        internal IReadOnlyList<OglPrimitive> Primitives => m_Primitives;

        private readonly List<OglPrimitive> m_Primitives;
        private readonly ConditionalWeakTable<TriangleMesh, OglMeshGeometry> m_MeshGeometries;

        internal OglGraphicsCanvas(IXModelView view, ConditionalWeakTable<TriangleMesh, OglMeshGeometry> meshGeometries)
        {
            View = view;
            m_MeshGeometries = meshGeometries;
            m_Primitives = new List<OglPrimitive>();
        }

        /// <inheritdoc/>
        public void DrawPoints(IReadOnlyList<Point> points, PointStyle style)
        {
            EnsureNotNull(points, nameof(points));
            EnsureNotNull(style, nameof(style));
            EnsureSize(style.Size, nameof(style));

            m_Primitives.Add(new OglPoints(points, style));
        }

        /// <inheritdoc/>
        public void DrawPolylines(IReadOnlyList<IReadOnlyList<Point>> polylines, LineStyle style)
        {
            EnsureNotNull(polylines, nameof(polylines));
            EnsureNotNull(style, nameof(style));
            EnsureSize(style.Width, nameof(style));

            if (polylines.Contains(null))
            {
                throw new ArgumentException("Polyline is not specified", nameof(polylines));
            }

            m_Primitives.Add(new OglPolylines(polylines, style));
        }

        /// <inheritdoc/>
        public void DrawArrow(Point start, Point end, LineStyle style)
        {
            EnsureNotNull(style, nameof(style));
            EnsureSize(style.Width, nameof(style));

            m_Primitives.Add(new OglArrow(start, end, style));
        }

        /// <inheritdoc/>
        public void DrawMesh(TriangleMesh mesh, SurfaceStyle style)
        {
            EnsureNotNull(mesh, nameof(mesh));
            EnsureNotNull(style, nameof(style));

            m_Primitives.Add(new OglMesh(m_MeshGeometries.GetValue(mesh, m => new OglMeshGeometry(m)), style));
        }

        private static void EnsureNotNull(object value, string name)
        {
            if (value == null)
            {
                throw new ArgumentNullException(name);
            }
        }

        private static void EnsureSize(double size, string name)
        {
            if (!(size > 0))
            {
                throw new ArgumentOutOfRangeException(name, size, "Size in pixels must be more than 0");
            }
        }
    }
}
