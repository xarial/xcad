//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using Xarial.XCad.Graphics.Enums;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Primitive drawn with the line style
    /// </summary>
    internal abstract class OglLinePrimitive : OglPrimitive
    {
        private const ushort DASHED_PATTERN = 0x0FFF;
        private const ushort DOTTED_PATTERN = 0x3333;

        protected float Width { get; }

        private readonly LineType_e m_Type;

        protected OglLinePrimitive(LineStyle style) : base(style)
        {
            Width = (float)style.Width;
            m_Type = style.Type;
        }

        protected override void DrawGeometry(OglView view)
        {
            Ogl.glDisable(Ogl.GL_LIGHTING);
            Ogl.glLineWidth(Width);
            Ogl.SetEnabled(Ogl.GL_LINE_STIPPLE, m_Type != LineType_e.Solid);
            Ogl.glLineStipple((int)Math.Max(1, Math.Round(Width)), GetPattern(m_Type));

            DrawLines(view);
        }

        protected abstract void DrawLines(OglView view);

        private static ushort GetPattern(LineType_e type)
        {
            switch (type)
            {
                case LineType_e.Solid:
                    return ushort.MaxValue;

                case LineType_e.Dashed:
                    return DASHED_PATTERN;

                case LineType_e.Dotted:
                    return DOTTED_PATTERN;

                default:
                    throw new NotSupportedException($"Line type '{type}' is not supported");
            }
        }
    }
}
