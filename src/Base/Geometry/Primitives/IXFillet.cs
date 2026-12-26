//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Geometry.Primitives
{
    /// <summary>
    /// Solid created from another solid by rounding all its edges
    /// </summary>
    public interface IXFillet : IXPrimitive
    {
        /// <summary>
        /// Body to round the edges of
        /// </summary>
        IXSolidBody Body { get; set; }

        /// <summary>
        /// Radius of the fillet in meters
        /// </summary>
        double Radius { get; set; }
    }
}
