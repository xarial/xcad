//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using Xarial.XCad.Documents;
using Xarial.XCad.Exceptions;
using Xarial.XCad.Services;
using Xarial.XCad.SolidWorks.Services;
using Xarial.XCad.Toolkit;

namespace Xarial.XCad.SolidWorks.Documents.Graphics
{
    /// <summary>
    /// Stores custom graphics contexts of the documents
    /// </summary>
    /// <remarks>Different instances of <see cref="SwDocument"/> can be created for the same document, all of them must use the same context</remarks>
    internal class CustomGraphicsRegistry : IDisposable
    {
        private readonly SwApplication m_App;
        private readonly Dictionary<SwDocument, IXCustomGraphicsContext> m_Contexts;

        internal CustomGraphicsRegistry(SwApplication app)
        {
            m_App = app;
            m_Contexts = new Dictionary<SwDocument, IXCustomGraphicsContext>(new XObjectEqualityComparer<SwDocument>());
        }

        internal IXCustomGraphicsContext GetContext(SwDocument doc)
        {
            if (!doc.IsCommitted)
            {
                throw new NonCommittedElementAccessException();
            }

            if (!m_Contexts.TryGetValue(doc, out var context))
            {
                context = m_App.Services.GetService<ICustomGraphicsContextProvider>().ProvideContext(doc);

                m_Contexts.Add(doc, context);
                doc.Disposed += OnDocumentDisposed;
            }

            return context;
        }

        private void OnDocumentDisposed(SwDocument doc)
        {
            var context = m_Contexts[doc];

            m_Contexts.Remove(doc);
            doc.Disposed -= OnDocumentDisposed;

            context.Dispose();
        }

        public void Dispose()
        {
            foreach (var doc in m_Contexts.Keys.ToArray())
            {
                OnDocumentDisposed(doc);
            }
        }
    }
}
