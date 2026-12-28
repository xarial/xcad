//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Drawing;

namespace Xarial.XCad.Graphics.Structures
{
    /// <summary>
    /// Common style of the primitives drawn on <see cref="IXGraphicsCanvas"/>
    /// </summary>
    public abstract class GraphicsStyle
    {
        /// <summary>
        /// Color of the primitive
        /// </summary>
        /// <remarks>Use the alpha channel to draw the transparent primitive</remarks>
        public Color Color { get; set; } = Color.Black;

        /// <summary>
        /// True to draw the primitive over the model, False to hide the parts of the primitive which are behind the model
        /// </summary>
        public bool IsAlwaysOnTop { get; set; }
    }
}
