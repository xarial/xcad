//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    internal class OglArrow : OglLinePrimitive
    {
        private const double MIN_HEAD_LENGTH = 12;
        private const double HEAD_LENGTH_FACTOR = 5;
        private const double HEAD_WIDTH_FACTOR = 0.35;

        private readonly Point m_Start;
        private readonly Point m_End;

        internal OglArrow(Point start, Point end, LineStyle style) : base(style)
        {
            m_Start = start;
            m_End = end;
        }

        protected override void DrawLines(OglView view)
        {
            var lineEnd = m_End;

            if (view.TryProject(m_End, out var endPos))
            {
                if (view.TryProject(m_Start, out var startPos))
                {
                    var dirX = (endPos.X - startPos.X) * view.Width / 2;
                    var dirY = (endPos.Y - startPos.Y) * view.Height / 2;
                    var length = Math.Sqrt(dirX * dirX + dirY * dirY);

                    if (length > 0)
                    {
                        var headLength = Math.Min(length, Math.Max(MIN_HEAD_LENGTH, Width * HEAD_LENGTH_FACTOR));

                        DrawHead(view, endPos, dirX / length * headLength, dirY / length * headLength);

                        lineEnd = GetPoint(startPos, endPos, 1 - headLength / length);
                    }
                }
            }

            new OglVertices(new Point[] { m_Start, lineEnd }, null).Draw(() => Ogl.glDrawArrays(Ogl.GL_LINE_STRIP, 0, 2));
        }

        /// <summary>
        /// Finds the point of the arrow by its position in the view
        /// </summary>
        /// <param name="startPos">Position of the start point</param>
        /// <param name="endPos">Position of the end point</param>
        /// <param name="viewParam">Position between the start and the end in the view from 0 to 1, which is not equal to the position in the model in the perspective view</param>
        private Point GetPoint(OglViewPosition startPos, OglViewPosition endPos, double viewParam)
        {
            var startFactor = viewParam * startPos.Distance;
            var param = startFactor / (startFactor + (1 - viewParam) * endPos.Distance);

            return m_Start.Move(m_End.ToVector().Subtract(m_Start.ToVector()).Scale(param));
        }

        private static void DrawHead(OglView view, OglViewPosition tip, double lengthX, double lengthY)
        {
            var pixelWidth = 2d / view.Width;
            var pixelHeight = 2d / view.Height;

            var baseX = tip.X - lengthX * pixelWidth;
            var baseY = tip.Y - lengthY * pixelHeight;
            var sideX = -lengthY * HEAD_WIDTH_FACTOR * pixelWidth;
            var sideY = lengthX * HEAD_WIDTH_FACTOR * pixelHeight;

            view.BeginViewCoordinates();

            Ogl.glBegin(Ogl.GL_TRIANGLES);
            Ogl.glVertex3d(tip.X, tip.Y, tip.Z);
            Ogl.glVertex3d(baseX + sideX, baseY + sideY, tip.Z);
            Ogl.glVertex3d(baseX - sideX, baseY - sideY, tip.Z);
            Ogl.glEnd();

            view.EndViewCoordinates();
        }
    }
}
