//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xarial.XCad.Base;
using Xarial.XCad.Documents;
using Xarial.XCad.SolidWorks.Documents;
using Xarial.XCad.SolidWorks.Documents.Graphics;
using Xarial.XCad.Toolkit.Graphics;

namespace Xarial.XCad.SolidWorks.Services
{
    /// <summary>
    /// Service to provide custom graphics context
    /// </summary>
    public interface ICustomGraphicsContextProvider
    {
        /// <summary>
        /// Provides custom graphics context for the specified document
        /// </summary>
        /// <param name="doc">Document</param>
        /// <remarks>This method is called once for each document, context is disposed when the document is closed</remarks>
        /// <returns>Custom graphics context</returns>
        IXCustomGraphicsContext ProvideContext(IXDocument doc);
    }

    internal class OglCustomGraphicsContextProvider : ICustomGraphicsContextProvider
    {
        private readonly IXLogger m_Logger;

        internal OglCustomGraphicsContextProvider(IXLogger logger)
        {
            m_Logger = logger;
        }

        public IXCustomGraphicsContext ProvideContext(IXDocument doc)
            => new SwOglCustomGraphicsContext((SwDocument)doc, m_Logger);
    }
}
