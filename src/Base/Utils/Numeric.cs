//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace Xarial.XCad.Utils
{
    /// <summary>
    /// Numeric utilities
    /// </summary>
    public static class Numeric
    {
        /// <summary>
        /// Default tolerance for numbers
        /// </summary>
        public const double DEFAULT_NUMERIC_TOLERANCE = 1E-12;

        /// <summary>
        /// Default tolerance for length
        /// </summary>
        public const double DEFAULT_LENGTH_TOLERANCE = 1E-8;

        /// <summary>
        /// Default tolerance for angle
        /// </summary>
        public const double DEFAULT_ANGLE_TOLERANCE = 1E-6;

        /// <summary>
        /// Compares two numbers with tolerance
        /// </summary>
        /// <param name="d1">First number</param>
        /// <param name="d2">Second number</param>
        /// <param name="tol">Tolerance</param>
        /// <returns>True if equal</returns>
        public static bool Compare(double d1, double d2, double tol = DEFAULT_NUMERIC_TOLERANCE) => Math.Abs(d1 - d2) < tol;

        /// <summary>
        /// Combines the hash codes of 3 numbers
        /// </summary>
        /// <param name="d1">First number</param>
        /// <param name="d2">Second number</param>
        /// <param name="d3">Third number</param>
        /// <returns>Hash code</returns>
        internal static int CombineHashCodes(double d1, double d2, double d3)
#if NET461
            => d1.GetHashCode() ^ d2.GetHashCode() ^ d3.GetHashCode();
#else
            => HashCode.Combine(d1, d2, d3);
#endif
    }
}
