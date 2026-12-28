//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Documents
{
    /// <summary>
    /// Provides graphics features to the <see cref="IXDocument"/>
    /// </summary>
    public interface IXDocumentGraphics
    {
        /// <summary>
        /// Provides access to custom graphics of this document
        /// </summary>
        IXCustomGraphicsContext Custom { get; }
    }
}
