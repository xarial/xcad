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
    /// Thrown when the renderer is registered in the same <see cref="IXCustomGraphicsContext"/> again
    /// </summary>
    public class GraphicsRendererAlreadyRegisteredException : Exception
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public GraphicsRendererAlreadyRegisteredException() : base("Renderer already registered")
        {
        }
    }
}
