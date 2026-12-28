//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;

namespace Xarial.XCad.Documents.Exceptions
{
    /// <summary>
    /// Thrown when the renderer to remove is not registered in the <see cref="IXCustomGraphicsContext"/>
    /// </summary>
    public class GraphicsRendererNotRegisteredException : Exception
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public GraphicsRendererNotRegisteredException() : base("Renderer is not registered")
        {
        }
    }
}
