//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections;
using System.Collections.Generic;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Exceptions;

namespace Xarial.XCad.Toolkit.Graphics
{
    /// <summary>
    /// Default context for custom graphics
    /// </summary>
    /// <remarks>This is placeholder context and does not render any graphics. Override this class to implement actual rendering</remarks>
    public abstract class CustomGraphicsContext : IXCustomGraphicsContext
    {
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private readonly List<IXCustomGraphicsRenderer> m_Renderers;

        /// <summary>
        /// Checks if this context has any renderers
        /// </summary>
        protected bool IsEmpty => m_Renderers.Count == 0;

        /// <summary>
        /// Default constructor
        /// </summary>
        public CustomGraphicsContext() 
        {
            m_Renderers = new List<IXCustomGraphicsRenderer>();
        }

        /// <inheritdoc/>
        public virtual IEnumerator<IXCustomGraphicsRenderer> GetEnumerator() => m_Renderers.GetEnumerator();

        /// <inheritdoc/>
        public virtual void RegisterRenderer(IXCustomGraphicsRenderer renderer)
        {
            if (renderer == null)
            {
                throw new ArgumentNullException(nameof(renderer));
            }

            if (!m_Renderers.Contains(renderer))
            {
                m_Renderers.Add(renderer);

                if (m_Renderers.Count == 1)
                {
                    Activate();
                }

                Update();
            }
            else
            {
                throw new GraphicsRendererAlreadyRegisteredException();
            }
        }

        /// <inheritdoc/>
        public virtual void UnregisterRenderer(IXCustomGraphicsRenderer renderer)
        {
            if (m_Renderers.Remove(renderer))
            {
                renderer.Dispose();

                if (IsEmpty)
                {
                    Deactivate();
                }

                Update();
            }
            else
            {
                throw new GraphicsRendererNotRegisteredException();
            }
        }

        /// <inheritdoc/>
        public abstract void Update();

        /// <summary>
        /// Called when the first renderer is registered
        /// </summary>
        /// <remarks>Subscribe to the drawing events of the application in this method</remarks>
        protected virtual void Activate()
        {
        }

        /// <summary>
        /// Called when the last renderer is unregistered
        /// </summary>
        /// <remarks>Unsubscribe from the drawing events of the application in this method</remarks>
        protected virtual void Deactivate()
        {
        }

        /// <inheritdoc/>
        public virtual void Dispose()
        {
            if (!IsEmpty)
            {
                foreach (var renderer in m_Renderers)
                {
                    renderer.Dispose();
                }

                m_Renderers.Clear();

                Deactivate();
            }
        }
    }
}
