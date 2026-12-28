//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl.Exceptions
{
    /// <summary>
    /// Thrown when the graphics is rendered in the thread which does not have the current OpenGL context
    /// </summary>
    public class OglContextNotFoundException : InvalidOperationException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public OglContextNotFoundException() : base("Current thread does not have the OpenGL context")
        {
        }
    }
}
