//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Graphics.Enums;

namespace Xarial.XCad.Graphics.Structures
{
    /// <summary>
    /// Style of the lines drawn on <see cref="IXGraphicsCanvas"/>
    /// </summary>
    public class LineStyle : GraphicsStyle
    {
        /// <summary>
        /// Width of the line in pixels
        /// </summary>
        /// <remarks>Maximum width can be limited by the graphics system</remarks>
        public double Width { get; set; } = 1.5;

        /// <summary>
        /// Pattern of the line
        /// </summary>
        public LineType_e Type { get; set; }
    }
}
