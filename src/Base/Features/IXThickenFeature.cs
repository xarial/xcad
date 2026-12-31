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
    /// Represents the feature which creates the solid by adding the constant thickness to one side of the surface (Thicken)
    /// </summary>
    public interface IXThickenFeature : IXFeature
    {
        /// <summary>
        /// Surface to thicken
        /// </summary>
        IXSheetBody Surface { get; set; }

        /// <summary>
        /// Plane, planar face or linear edge which defines the side of the surface where the thickness is added
        /// </summary>
        IXSelObject Direction { get; set; }

        /// <summary>
        /// Thickness in meters
        /// </summary>
        double Thickness { get; set; }
    }
}
