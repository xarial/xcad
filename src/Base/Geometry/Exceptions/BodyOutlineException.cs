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
    /// Thrown when the outline of the body cannot be found
    /// </summary>
    public class BodyOutlineException : Exception, IUserException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public BodyOutlineException() : base("Outline of the body cannot be found in this direction")
        {
        }
    }
}
