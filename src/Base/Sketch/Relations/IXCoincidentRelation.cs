//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Sketch.Relations
{
    /// <summary>
    /// Point lies on another point, segment or plane
    /// </summary>
    /// <remarks>Point is projected if it is related to the point outside of the plane of the 2D sketch</remarks>
    public interface IXCoincidentRelation : IXSketchRelation
    {
    }
}
