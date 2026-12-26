//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Xarial.XCad.Base;
using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Geometry.Evaluation
{
    /// <summary>
    /// Provides the tesselation data for the geometry
    /// </summary>
    public interface IXTessellation : IEvaluation
    {
        /// <summary>
        /// Triangle mesh of the tesselation, including the normals of the vertices
        /// </summary>
        TriangleMesh Mesh { get; }
    }

    /// <summary>
    /// Additional methods of <see cref="IXTessellation"/>
    /// </summary>
    public static class XTessellationExtension 
    {
        /// <summary>
        /// Enumerates triangulation of the tesselation
        /// </summary>
        /// <param name="tess">Tesselation</param>
        /// <returns>Triangles</returns>
        public static IEnumerable<TesselationTriangle> EnumerateTriangles(this IXTessellation tess)
            => tess.Mesh.EnumerateTriangles();
    }

    /// <summary>
    /// Tesselation specific to the assembly
    /// </summary>
    public interface IXAssemblyTessellation : IXTessellation, IAssemblyEvaluation
    {
    }

    /// <summary>
    /// Face-specific tesselation
    /// </summary>
    public interface IXFaceTesselation : IXTessellation 
    {
        /// <summary>
        /// Faces to get tesselation for
        /// </summary>
        new IXFace[] Scope { get; set;}
    }
}
