//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using Xarial.XCad.Exceptions;

namespace Xarial.XCad.Features.Exceptions
{
    /// <summary>
    /// Thrown when the rollback bar cannot be moved to the specified position of the feature tree
    /// </summary>
    public class FeatureRollBackException : Exception, IUserException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public FeatureRollBackException() : base("Failed to move the rollback bar")
        {
        }
    }
}
