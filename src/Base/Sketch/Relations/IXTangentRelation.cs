//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Sketch.Relations
{
    /// <summary>
    /// Segments have the same direction where they touch each other
    /// </summary>
    /// <remarks>At least one of the segments is an arc, ellipse or spline. End points of the segments can be used instead of the segments, in this case they are also coincident</remarks>
    public interface IXTangentRelation : IXSketchRelation
    {
    }
}
