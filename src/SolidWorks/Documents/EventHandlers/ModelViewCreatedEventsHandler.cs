//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using SolidWorks.Interop.sldworks;
using System;
using Xarial.XCad.Base;
using Xarial.XCad.SolidWorks.Utils;

namespace Xarial.XCad.SolidWorks.Documents.EventHandlers
{
    internal class ModelViewCreatedEventsHandler : SwModelEventsHandler<Action<ISwModelView>>
    {
        private readonly IXLogger m_Logger;

        internal ModelViewCreatedEventsHandler(SwDocument doc, ISwApplication app, IXLogger logger) : base(doc, app)
        {
            m_Logger = logger;
        }

        protected override void SubscribeAssemblyEvents(AssemblyDoc assm)
        {
            assm.ViewNewNotify2 += OnViewNewNotify;
        }

        protected override void SubscribeDrawingEvents(DrawingDoc drw)
        {
            drw.ViewNewNotify2 += OnViewNewNotify;
        }

        protected override void SubscribePartEvents(PartDoc part)
        {
            part.ViewNewNotify2 += OnViewNewNotify;
        }

        protected override void UnsubscribeAssemblyEvents(AssemblyDoc assm)
        {
            assm.ViewNewNotify2 -= OnViewNewNotify;
        }

        protected override void UnsubscribeDrawingEvents(DrawingDoc drw)
        {
            drw.ViewNewNotify2 -= OnViewNewNotify;
        }

        protected override void UnsubscribePartEvents(PartDoc part)
        {
            part.ViewNewNotify2 -= OnViewNewNotify;
        }

        private int OnViewNewNotify(object viewBeingAdded)
        {
            try
            {
                Delegate?.Invoke(m_Doc.CreateObjectFromDispatch<ISwModelView>(viewBeingAdded));
            }
            catch (Exception ex)
            {
                m_Logger.Log(ex);
            }

            return HResult.S_OK;
        }
    }
}
