//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Features
{
    /// <summary>
    /// Represents the feature which connects the profiles, optionally following the guide curves
    /// </summary>
    /// <remarks>See <see cref="IXSolidLoftFeature"/> for the solid and <see cref="IXSurfaceLoftFeature"/> for the surface</remarks>
    public interface IXLoftFeature : IXFeature
    {
        /// <summary>
        /// Profiles of this loft
        /// </summary>
        /// <remarks>2 or more sketches, sketch segments, edges or faces in the order they are connected by the loft</remarks>
        IXSelObject[] Profiles { get; set; }

        /// <summary>
        /// Guide curves of this loft
        /// </summary>
        /// <remarks>Sketches, sketch segments or edges in the order they are crossed by the profiles. Null or empty if the loft is only defined by the profiles</remarks>
        IXSelObject[] Guides { get; set; }
    }
}
