//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Drawing;
using Xarial.XCad.Documents;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics;
using Xarial.XCad.Graphics.Enums;
using Xarial.XCad.Graphics.Structures;
using Point = Xarial.XCad.Geometry.Structures.Point;

namespace SwAddInExample
{
    public class CanvasPrimitivesRenderer : IXCustomGraphicsRenderer
    {
        private readonly Box3D m_Box;
        private readonly TriangleMesh m_Mesh;

        public CanvasPrimitivesRenderer(Box3D box)
        {
            m_Box = box;

            m_Mesh = new TriangleMesh(
                new Point[] { box.GetLeftBottomBack(), box.GetRightBottomBack(), box.GetLeftTopBack(), box.GetLeftBottomFront() },
                new int[] { 0, 2, 1, 0, 1, 3, 0, 3, 2, 1, 2, 3 });
        }

        public void Render(IXGraphicsCanvas canvas)
        {
            var origin = m_Box.GetLeftBottomBack();
            var right = m_Box.GetRightBottomBack();
            var top = m_Box.GetLeftTopBack();
            var front = m_Box.GetLeftBottomFront();

            canvas.DrawMesh(m_Mesh, new SurfaceStyle() { Color = Color.Orange });

            canvas.DrawPolygon(new Point[] { front, m_Box.GetRightBottomFront(), m_Box.GetRightTopFront(), m_Box.GetLeftTopFront() },
                new SurfaceStyle() { Color = Color.FromArgb(60, Color.SteelBlue), IsShaded = false });

            canvas.DrawBox(m_Box, new LineStyle() { Color = Color.DimGray, Type = LineType_e.Dashed });

            canvas.DrawArrow(origin, right, new LineStyle() { Color = Color.Red, Width = 2, IsAlwaysOnTop = true });
            canvas.DrawArrow(origin, top, new LineStyle() { Color = Color.Green, Width = 2, IsAlwaysOnTop = true });
            canvas.DrawArrow(origin, front, new LineStyle() { Color = Color.Blue, Width = 2, IsAlwaysOnTop = true });

            canvas.DrawPoint(origin, new PointStyle() { Color = Color.Purple, Size = 10, IsAlwaysOnTop = true });
        }

        public void Dispose()
        {
        }
    }
}
