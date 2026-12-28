//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Drawing;
using Xarial.XCad.Graphics.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Primitive recorded by <see cref="OglGraphicsCanvas"/>
    /// </summary>
    internal abstract class OglPrimitive
    {
        internal bool IsAlwaysOnTop { get; }

        internal bool IsTransparent => m_Color.A < byte.MaxValue;

        private readonly Color m_Color;

        protected OglPrimitive(GraphicsStyle style)
        {
            m_Color = style.Color;
            IsAlwaysOnTop = style.IsAlwaysOnTop;
        }

        internal void Draw(OglView view)
        {
            Ogl.glColor4ub(m_Color.R, m_Color.G, m_Color.B, m_Color.A);

            DrawGeometry(view);
        }

        protected abstract void DrawGeometry(OglView view);
    }
}
