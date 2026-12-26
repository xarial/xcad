//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry.Curves;

namespace Xarial.XCad.Geometry.Primitives
{
    /// <summary>
    /// Represents loft through the profile and guide curves
    /// </summary>
    public interface IXLoft : IXPrimitive
    {
        /// <summary>
        /// Profiles of this loft
        /// </summary>
        /// <remarks>2 or more open or closed curves in the order they are connected by the loft</remarks>
        IXCurve[] Profiles { get; set; }

        /// <summary>
        /// Guides of this loft
        /// </summary>
        /// <remarks>Curves in the order they are crossed by the profiles. Each guide must cross each profile, see <see cref="Services.IMemoryGeometryBuilderToleranceProvider.Intersection"/> for the allowed gap.
        /// Null or empty if the loft is only defined by the profiles</remarks>
        IXCurve[] Guides { get; set; }
    }
}
