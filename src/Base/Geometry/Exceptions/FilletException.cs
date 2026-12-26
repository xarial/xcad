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
    /// Thrown when the edges of the body cannot be rounded
    /// </summary>
    public class FilletException : Exception, IUserException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="error">Error description</param>
        /// <param name="innerException">Source error or null</param>
        public FilletException(string error, Exception innerException = null) : base(error, innerException)
        {
        }
    }
}
