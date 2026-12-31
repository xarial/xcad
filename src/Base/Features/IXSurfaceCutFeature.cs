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
    /// Represents the feature which removes the part of the solids on one side of the surface or plane (Cut With Surface)
    /// </summary>
    public interface IXSurfaceCutFeature : IXFeature
    {
        /// <summary>
        /// Bodies to cut
        /// </summary>
        IXSolidBody[] Bodies { get; set; }

        /// <summary>
        /// Plane, planar face or surface body to cut with
        /// </summary>
        IXSelObject Tool { get; set; }

        /// <summary>
        /// Plane, planar face or linear edge which defines the side to remove
        /// </summary>
        /// <remarks>Part of the bodies on the side of <see cref="Tool"/> where this direction looks to is removed</remarks>
        IXSelObject Direction { get; set; }
    }
}
