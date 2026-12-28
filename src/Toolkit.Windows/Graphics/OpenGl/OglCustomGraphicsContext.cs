//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Documents;
using Xarial.XCad.Toolkit.Graphics;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Context for custom graphics of the application which draws its views in OpenGL
    /// </summary>
    /// <remarks>Override <see cref="CustomGraphicsContext.Activate"/> and <see cref="CustomGraphicsContext.Deactivate"/> to subscribe to the drawing events of the views
    /// and call <see cref="Render(IXModelView)"/> from the handler</remarks>
    public abstract class OglCustomGraphicsContext : CustomGraphicsContext
    {
        private readonly OglCanvasPresenter m_Presenter;

        /// <summary>
        /// Default constructor
        /// </summary>
        protected OglCustomGraphicsContext()
        {
            m_Presenter = new OglCanvasPresenter();
        }

        /// <summary>
        /// Draws the graphics of all renderers in the current OpenGL context
        /// </summary>
        /// <param name="view">View which is drawn</param>
        /// <remarks>Call this method every time the view is drawn, after the model is drawn and before the buffers are swapped</remarks>
        protected void Render(IXModelView view)
        {
            var canvas = m_Presenter.CreateCanvas(view);

            foreach (var renderer in this)
            {
                renderer.Render(canvas);
            }

            m_Presenter.Draw(canvas);
        }
    }
}
