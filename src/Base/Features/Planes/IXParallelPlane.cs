//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features.Planes
{
    /// <summary>
    /// Plane is parallel to the first plane or line and passes through other entities
    /// </summary>
    /// <remarks><see cref="IXRelativePlane.Entities"/>: Plane and point or line. Alternatively line and the points or another line</remarks>
    public interface IXParallelPlane : IXRelativePlane
    {
    }
}
