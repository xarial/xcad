//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using Xarial.XCad.Exceptions;

namespace Xarial.XCad.Geometry.Exceptions
{
    /// <summary>
    /// Thrown when the surface cannot be thickened
    /// </summary>
    public class ThickenException : Exception, IUserException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public ThickenException() : base("Surface is bent too much for this thickness")
        {
        }
    }
}
