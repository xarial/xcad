//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features.Planes
{
    /// <summary>
    /// Plane passes through the entities
    /// </summary>
    /// <remarks><see cref="IXRelativePlane.Entities"/>: Three points, line and point, two lines or a single plane</remarks>
    public interface IXCoincidentPlane : IXRelativePlane
    {
    }
}
