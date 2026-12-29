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
    /// Thrown when the curve cannot be offset
    /// </summary>
    public class CurveOffsetException : Exception, IUserException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public CurveOffsetException() : base("Curve cannot be offset by this distance. Curve must be planar and the distance must fit its radius")
        {
        }
    }
}
