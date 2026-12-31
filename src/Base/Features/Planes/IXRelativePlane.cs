//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features.Planes
{
    /// <summary>
    /// Represents the plane which position is defined by other entities
    /// </summary>
    /// <remarks>Specific types of the planes are defined by the derived interfaces, e.g. <see cref="IXParallelPlane"/>. <see cref="IXPlane.Plane"/> is calculated from the entities and cannot be changed</remarks>
    public interface IXRelativePlane : IXPlane
    {
        /// <summary>
        /// Entities which define the position of this plane
        /// </summary>
        /// <remarks>Points, lines, edges, planes and planar faces</remarks>
        IXSelObject[] Entities { get; set; }
    }
}
