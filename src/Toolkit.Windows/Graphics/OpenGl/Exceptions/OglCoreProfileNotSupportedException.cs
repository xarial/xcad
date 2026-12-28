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
    /// Thrown when the OpenGL context of the application only supports the functions of the core profile
    /// </summary>
    public class OglCoreProfileNotSupportedException : NotSupportedException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public OglCoreProfileNotSupportedException() : base("OpenGL context must support the compatibility profile")
        {
        }
    }
}
