//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Documents;

namespace Xarial.XCad.SolidWorks.Documents
{
    internal class SwDocumentGraphics : IXDocumentGraphics
    {
        private readonly SwDocument m_Doc;

        internal SwDocumentGraphics(SwDocument doc)
        {
            m_Doc = doc;
        }

        public IXCustomGraphicsContext Custom => m_Doc.OwnerApplication.CustomGraphicsRegistry.GetContext(m_Doc);
    }
}
