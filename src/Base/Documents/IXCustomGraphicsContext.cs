//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;

namespace Xarial.XCad.Documents
{
    /// <summary>
    /// Context to draw the custom graphics
    /// </summary>
    /// <remarks>Graphics is displayed in all views of the document</remarks>
    public interface IXCustomGraphicsContext : IDisposable, IEnumerable<IXCustomGraphicsRenderer>
    {
        /// <summary>
        /// Registers specific renderer
        /// </summary>
        /// <param name="renderer">Renderer</param>
        void RegisterRenderer(IXCustomGraphicsRenderer renderer);

        /// <summary>
        /// Unregisters renderer
        /// </summary>
        /// <param name="renderer">Renderer</param>
        void UnregisterRenderer(IXCustomGraphicsRenderer renderer);

        /// <summary>
        /// Draws the graphics again in all views of the document
        /// </summary>
        /// <remarks>Call this method when the graphics of the registered renderers is changed</remarks>
        void Update();
    }
}
