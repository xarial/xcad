//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Sketch.Relations
{
    /// <summary>
    /// Represents the geometric relation in the sketch
    /// </summary>
    /// <remarks>Specific types of the relations are defined by the derived interfaces, e.g. <see cref="IXTangentRelation"/></remarks>
    public interface IXSketchRelation : IXSelObject
    {
        /// <summary>
        /// Entities this relation is applied to
        /// </summary>
        /// <remarks>Entities of the sketch (<see cref="IXSketchPoint"/>, <see cref="IXSketchSegment"/>) and the external geometry, e.g. <see cref="Xarial.XCad.Features.IXPlane"/> or <see cref="Xarial.XCad.Geometry.IXEdge"/></remarks>
        IXSelObject[] Entities { get; set; }
    }
}
