//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features.Planes
{
    /// <summary>
    /// Plane is perpendicular to the first plane or line and passes through other entities
    /// </summary>
    /// <remarks><see cref="IXRelativePlane.Entities"/>: Line and point. Alternatively plane and line or two points</remarks>
    public interface IXPerpendicularPlane : IXRelativePlane
    {
    }
}
