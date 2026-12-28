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

namespace Xarial.XCad.SolidWorks.Documents.Graphics
{
    /// <summary>
    /// Handles the drawing events of the view
    /// </summary>
    internal class SwModelViewDrawHandler : IDisposable
    {
        internal event Action<ISwModelView> Drawing;

        internal event Action<SwModelViewDrawHandler> Destroyed;

        internal ISwModelView View { get; }

        private readonly ModelView m_View;
        private readonly IXLogger m_Logger;

        private string m_LastError;

        internal SwModelViewDrawHandler(ISwModelView view, IXLogger logger)
        {
            View = view;
            m_View = (ModelView)view.View;
            m_Logger = logger;

            m_View.BufferSwapNotify += OnBufferSwapNotify;
            m_View.DestroyNotify2 += OnDestroyNotify;
        }

        private int OnBufferSwapNotify()
        {
            try
            {
                Drawing?.Invoke(View);
                m_LastError = null;
            }
            catch (Exception ex)
            {
                if (m_LastError != ex.Message)
                {
                    m_LastError = ex.Message;
                    m_Logger.Log(ex);
                }
            }

            return HResult.S_OK;
        }

        private int OnDestroyNotify(int destroyType)
        {
            try
            {
                Destroyed?.Invoke(this);
            }
            catch (Exception ex)
            {
                m_Logger.Log(ex);
            }

            return HResult.S_OK;
        }

        public void Dispose()
        {
            m_View.BufferSwapNotify -= OnBufferSwapNotify;
            m_View.DestroyNotify2 -= OnDestroyNotify;
        }
    }
}
