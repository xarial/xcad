//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    internal class OglMesh : OglPrimitive
    {
        private readonly OglMeshGeometry m_Geometry;
        private readonly bool m_IsShaded;

        internal OglMesh(OglMeshGeometry geometry, SurfaceStyle style) : base(style)
        {
            m_Geometry = geometry;
            m_IsShaded = style.IsShaded;
        }

        protected override void DrawGeometry(OglView view)
        {
            Ogl.SetEnabled(Ogl.GL_LIGHTING, m_IsShaded);

            m_Geometry.Draw(view.BufferStorage);
        }
    }
}
