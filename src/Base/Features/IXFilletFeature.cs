//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features
{
    /// <summary>
    /// Represents the feature which rounds the edges with the constant radius (Fillet)
    /// </summary>
    public interface IXFilletFeature : IXFeature
    {
        /// <summary>
        /// Entities to round
        /// </summary>
        /// <remarks>Edges, faces or solid bodies. All edges of the face or body are rounded</remarks>
        IXSelObject[] Entities { get; set; }

        /// <summary>
        /// Radius of the fillet in meters
        /// </summary>
        double Radius { get; set; }
    }
}
