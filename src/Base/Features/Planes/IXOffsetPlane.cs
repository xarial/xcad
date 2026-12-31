//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features.Planes
{
    /// <summary>
    /// Plane is parallel to another plane at the distance from it
    /// </summary>
    /// <remarks><see cref="IXRelativePlane.Entities"/>: Plane or planar face</remarks>
    public interface IXOffsetPlane : IXRelativePlane
    {
        /// <summary>
        /// Distance in meters
        /// </summary>
        /// <remarks>Negative value moves the plane against the normal of the entity</remarks>
        double Distance { get; set; }
    }
}
