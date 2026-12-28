//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Graphics.Structures
{
    /// <summary>
    /// Style of the meshes drawn on <see cref="IXGraphicsCanvas"/>
    /// </summary>
    public class SurfaceStyle : GraphicsStyle
    {
        /// <summary>
        /// True to shade the surface depending on its direction to the view, False to fill the surface with the color
        /// </summary>
        public bool IsShaded { get; set; } = true;
    }
}
