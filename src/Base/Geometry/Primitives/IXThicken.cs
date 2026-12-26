//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Geometry.Primitives
{
    /// <summary>
    /// Solid created from the sheet body by adding the constant thickness to one side
    /// </summary>
    public interface IXThicken : IXPrimitive
    {
        /// <summary>
        /// Sheet body to thicken
        /// </summary>
        IXSheetBody Body { get; set; }

        /// <summary>
        /// Direction which defines the side of the sheet body where the thickness is added
        /// </summary>
        Vector Direction { get; set; }

        /// <summary>
        /// Thickness
        /// </summary>
        double Thickness { get; set; }
    }
}
