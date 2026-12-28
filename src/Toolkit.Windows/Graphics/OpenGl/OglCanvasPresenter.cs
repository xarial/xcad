//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Xarial.XCad.Documents;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Toolkit.Windows.Graphics.OpenGl.Exceptions;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Draws the canvas in the current OpenGL context
    /// </summary>
    /// <remarks>State of the context is restored after drawing. Context must support the compatibility profile</remarks>
    public class OglCanvasPresenter
    {
        private const double ON_TOP_DEPTH_FACTOR = 0.01;

        private readonly ConditionalWeakTable<TriangleMesh, OglMeshGeometry> m_MeshGeometries;

        private IntPtr m_Context;
        private OglExtensions m_Extensions;

        /// <summary>
        /// Default constructor
        /// </summary>
        public OglCanvasPresenter()
        {
            m_MeshGeometries = new ConditionalWeakTable<TriangleMesh, OglMeshGeometry>();
        }

        /// <summary>
        /// Creates the empty canvas
        /// </summary>
        /// <param name="view">View where the primitives are drawn</param>
        /// <returns>Canvas</returns>
        /// <remarks>All canvases of this presenter share the data prepared for the meshes, so the same mesh is drawn faster the next time</remarks>
        public OglGraphicsCanvas CreateCanvas(IXModelView view) => new OglGraphicsCanvas(view, m_MeshGeometries);

        /// <summary>
        /// Draws the primitives of the canvas
        /// </summary>
        /// <param name="canvas">Canvas to draw</param>
        /// <remarks>Matrices of the context must convert the coordinates of the model (in meters) to the view</remarks>
        /// <exception cref="OglContextNotFoundException"/>
        /// <exception cref="OglCoreProfileNotSupportedException"/>
        public void Draw(OglGraphicsCanvas canvas)
        {
            if (canvas == null)
            {
                throw new ArgumentNullException(nameof(canvas));
            }

            var primitives = canvas.Primitives
                .OrderBy(p => p.IsAlwaysOnTop).ThenBy(p => p.IsTransparent).ToArray();

            if (primitives.Length > 0)
            {
                using (new OglState(GetExtensions()))
                {
                    var view = OglView.FromCurrentContext(OglBufferStorageRegistry.Current.GetStorage(m_Context, m_Extensions));
                    var onTopDepth = view.NearDepth + (view.FarDepth - view.NearDepth) * ON_TOP_DEPTH_FACTOR;

                    foreach (var primitive in primitives)
                    {
                        Ogl.glDepthRange(view.NearDepth, primitive.IsAlwaysOnTop ? onTopDepth : view.FarDepth);
                        Ogl.glDepthMask(!primitive.IsTransparent);

                        primitive.Draw(view);
                    }
                }
            }
        }

        private OglExtensions GetExtensions()
        {
            var context = Ogl.wglGetCurrentContext();

            if (context == IntPtr.Zero)
            {
                throw new OglContextNotFoundException();
            }

            if (m_Extensions == null || m_Context != context)
            {
                m_Extensions = OglExtensions.FromCurrentContext();
                m_Context = context;
            }

            return m_Extensions;
        }
    }
}
