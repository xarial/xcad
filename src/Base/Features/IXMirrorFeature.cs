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
    /// Represents the feature which creates the mirror images of the bodies (Mirror)
    /// </summary>
    public interface IXMirrorFeature : IXFeature
    {
        /// <summary>
        /// Bodies to mirror
        /// </summary>
        /// <remarks>Mirror images are created as new bodies, these bodies are not changed</remarks>
        IXBody[] Bodies { get; set; }

        /// <summary>
        /// Plane or planar face to mirror about
        /// </summary>
        IXPlanarRegion Plane { get; set; }
    }
}
