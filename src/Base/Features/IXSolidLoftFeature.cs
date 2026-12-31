//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry;

namespace Xarial.XCad.Features
{
    /// <summary>
    /// Represents the solid loft feature (Lofted Boss/Base)
    /// </summary>
    /// <remarks>All profiles must be closed</remarks>
    public interface IXSolidLoftFeature : IXLoftFeature
    {
        /// <summary>
        /// Bodies the loft is merged with
        /// </summary>
        /// <remarks>Null or empty to create the separate body</remarks>
        IXSolidBody[] MergeBodies { get; set; }
    }
}
