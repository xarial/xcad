//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using SolidWorks.Interop.sldworks;
using System.Collections.Generic;
using System.Linq;
using Xarial.XCad.Base;
using Xarial.XCad.SolidWorks.Documents.EventHandlers;
using Xarial.XCad.Toolkit.Windows.Graphics.OpenGl;

namespace Xarial.XCad.SolidWorks.Documents.Graphics
{
    internal class SwOglCustomGraphicsContext : OglCustomGraphicsContext
    {
        private readonly SwDocument m_Doc;
        private readonly IXLogger m_Logger;

        private readonly ModelViewCreatedEventsHandler m_ViewCreatedHandler;
        private readonly List<SwModelViewDrawHandler> m_Views;

        internal SwOglCustomGraphicsContext(SwDocument doc, IXLogger logger)
        {
            m_Doc = doc;
            m_Logger = logger;

            m_ViewCreatedHandler = new ModelViewCreatedEventsHandler(doc, doc.OwnerApplication, logger);
            m_Views = new List<SwModelViewDrawHandler>();
        }

        public override void Update()
        {
            var activeView = m_Doc.ModelViews.Active;

            if (activeView != null)
            {
                foreach (var view in IterateViews())
                {
                    if (view.Equals(activeView))
                    {
                        view.Update();
                    }
                    else
                    {
                        view.View.GraphicsRedraw(null);
                    }
                }
            }
        }

        protected override void Activate()
        {
            m_ViewCreatedHandler.Attach(AddView);

            foreach (var view in IterateViews())
            {
                AddView(view);
            }
        }

        protected override void Deactivate()
        {
            m_ViewCreatedHandler.Detach(AddView);

            foreach (var view in m_Views.ToArray())
            {
                RemoveView(view);
            }
        }

        private void AddView(ISwModelView view)
        {
            if (!m_Views.Any(v => v.View.Equals(view)))
            {
                var handler = new SwModelViewDrawHandler(view, m_Logger);

                handler.Drawing += Render;
                handler.Destroyed += RemoveView;

                m_Views.Add(handler);
            }
        }

        private void RemoveView(SwModelViewDrawHandler view)
        {
            m_Views.Remove(view);

            view.Drawing -= Render;
            view.Destroyed -= RemoveView;

            view.Dispose();
        }

        private IEnumerable<ISwModelView> IterateViews()
        {
            var view = m_Doc.Model.IGetFirstModelView();

            while (view != null)
            {
                yield return m_Doc.CreateObjectFromDispatch<ISwModelView>(view);
                view = view.IGetNext();
            }
        }
    }
}
