//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using Xarial.XCad.Graphics;

namespace Xarial.XCad.Documents
{
    /// <summary>
    /// Custom rendered
    /// </summary>
    /// <remarks>Use <see cref="IXCustomGraphicsContext.RegisterRenderer(IXCustomGraphicsRenderer)"/> to register render</remarks>
    public interface IXCustomGraphicsRenderer : IDisposable 
    {
        /// <summary>
        /// Renders the custom graphics
        /// </summary>
        /// <param name="canvas">Canvas to draw the primitives, only valid within this call</param>
        /// <remarks>This method is called every time any view of the document is drawn, see <see cref="IXGraphicsCanvas.View"/>.
        /// Use <see cref="IXCustomGraphicsContext.Update"/> to draw the changed graphics.
        /// Primitives of the <paramref name="canvas"/> do not depend on the graphics system of the application.
        /// Alternatively ignore the drawing methods of the <paramref name="canvas"/> and call the functions of the graphics system (e.g. OpenGL) directly,
        /// this graphics is drawn before the primitives of the <paramref name="canvas"/></remarks>
        void Render(IXGraphicsCanvas canvas);
    }
}
