//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features.Planes
{
    /// <summary>
    /// Plane is at the angle to the first plane
    /// </summary>
    /// <remarks><see cref="IXRelativePlane.Entities"/>: Plane and the axis of the rotation: line, two points or another plane and the point, where the axis is perpendicular to this plane</remarks>
    public interface IXAnglePlane : IXRelativePlane
    {
        /// <summary>
        /// Angle in radians
        /// </summary>
        double Angle { get; set; }
    }
}
