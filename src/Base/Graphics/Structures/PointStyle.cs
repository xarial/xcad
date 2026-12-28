//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Graphics.Structures
{
    /// <summary>
    /// Style of the points drawn on <see cref="IXGraphicsCanvas"/>
    /// </summary>
    public class PointStyle : GraphicsStyle
    {
        /// <summary>
        /// Diameter of the point in pixels
        /// </summary>
        public double Size { get; set; } = 8;
    }
}
