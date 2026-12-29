//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry;
using Xarial.XCad.Geometry.Primitives;

namespace Xarial.XCad.Services
{
    /// <summary>
    /// Service provides tolerance values to perform operations in the <see cref="IXMemoryGeometryBuilder"/>
    /// </summary>
    public interface IMemoryGeometryBuilderToleranceProvider
    {
        /// <summary>
        /// Tolerance for bodies knitting operations
        /// </summary>
        /// <remarks>Used in <see cref="IXKnit"/></remarks>
        double Knitting { get; }

        /// <summary>
        /// Tolerance for trimming the sheet bodies
        /// </summary>
        double Trimming { get; }

        /// <summary>
        /// Tolerance for comparing numbers
        /// </summary>
        double Numeric { get; }

        /// <summary>
        /// Tolerance for comparing lengths
        /// </summary>
        double Length { get; }

        /// <summary>
        /// Tolerance for comparing angles
        /// </summary>
        double Angle { get; }

        /// <summary>
        /// Tolerance for comparing directions
        /// </summary>
        double Direction { get; }

        /// <summary>
        /// Maximum gap between the curves which are considered as intersecting
        /// </summary>
        /// <remarks>Used in <see cref="IXLoft"/> of <see cref="IXMemoryMeshGeometryBuilder"/>. CAD systems use the tolerance of their own geometry kernel</remarks>
        double Intersection { get; }

        /// <summary>
        /// Tolerance for finding the outline of the body
        /// </summary>
        /// <remarks>Used in <see cref="IXBody.GetOutline(Geometry.Structures.Vector, bool)"/></remarks>
        double Outline { get; }

        /// <summary>
        /// Maximum length of the edges of the triangles when the curved geometry is approximated by the mesh
        /// </summary>
        /// <remarks>Value is approximate. Used in <see cref="IXMemoryMeshGeometryBuilder"/></remarks>
        double MaxEdgeLength { get; }
    }
}
