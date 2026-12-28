//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Collections.Generic;
using System.Linq;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    internal class OglPolylines : OglLinePrimitive
    {
        private readonly OglVertices m_Vertices;
        private readonly IReadOnlyList<int> m_Counts;

        internal OglPolylines(IReadOnlyList<IReadOnlyList<Point>> polylines, LineStyle style) : base(style)
        {
            m_Vertices = new OglVertices(polylines.SelectMany(p => p).ToArray(), null);
            m_Counts = polylines.Select(p => p.Count).ToArray();
        }

        protected override void DrawLines(OglView view) => m_Vertices.Draw(() =>
        {
            var first = 0;

            foreach (var count in m_Counts)
            {
                Ogl.glDrawArrays(Ogl.GL_LINE_STRIP, first, count);
                first += count;
            }
        });
    }
}
