//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Text;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Geometry.Wires;

namespace Xarial.XCad.Geometry.Curves
{
    /// <summary>
    /// Represents the spline curve
    /// </summary>
    /// <remarks>Spline created with <see cref="IXWireGeometryBuilder"/> passes through all <see cref="Points"/>. Shape between the points depends on the geometry builder</remarks>
    public interface IXSplineCurve : IXCurve, IXSpline
    {
        /// <summary>
        /// Points the spline passes through
        /// </summary>
        /// <remarks>Null if the existing spline does not provide the points it was created from</remarks>
        SplineHandle[] Points { get; set; }
    }
}
