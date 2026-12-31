//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Sketch.Relations
{
    /// <summary>
    /// Point is at the intersection of the curve with the plane of the sketch
    /// </summary>
    /// <remarks>Entities are the point and the curve outside of the sketch, e.g. the segment of another sketch or the edge</remarks>
    public interface IXPierceRelation : IXSketchRelation
    {
    }
}
