//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Graphics;

namespace Xarial.XCad.Documents
{
    /// <summary>
    /// Provides graphics features to the <see cref="IXDocument3D"/>
    /// </summary>
    public interface IXDocument3DGraphics : IXDocumentGraphics
    {
        /// <summary>
        /// Pre-creates callout instance
        /// </summary>
        /// <returns>Instance of the callout</returns>
        IXCallout PreCreateCallout();

        /// <summary>
        /// Pre-creates triad manipulator
        /// </summary>
        /// <returns>Instance of triad manipulator</returns>
        IXTriad PreCreateTriad();

        /// <summary>
        /// Pre-creates drag arrow manipulator
        /// </summary>
        /// <returns>Instance of drag arrow manipulator</returns>
        IXDragArrow PreCreateDragArrow();
    }
}
