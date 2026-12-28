//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Collections.Generic;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    internal class OglPoints : OglPrimitive
    {
        private readonly OglVertices m_Vertices;
        private readonly float m_Size;

        internal OglPoints(IReadOnlyList<Point> points, PointStyle style) : base(style)
        {
            m_Vertices = new OglVertices(points, null);
            m_Size = (float)style.Size;
        }

        protected override void DrawGeometry(OglView view)
        {
            Ogl.glDisable(Ogl.GL_LIGHTING);
            Ogl.glPointSize(m_Size);

            m_Vertices.Draw(() => Ogl.glDrawArrays(Ogl.GL_POINTS, 0, m_Vertices.Count));
        }
    }
}
