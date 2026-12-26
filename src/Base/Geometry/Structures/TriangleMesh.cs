//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;

namespace Xarial.XCad.Geometry.Structures
{
    /// <summary>
    /// Indexed triangle mesh
    /// </summary>
    /// <remarks>Data of the mesh must not be modified, use <see cref="Scale(double)"/> and <see cref="Transform(TransformMatrix)"/> to create the changed mesh</remarks>
    public class TriangleMesh
    {
        /// <summary>
        /// Positions of the vertices
        /// </summary>
        public IReadOnlyList<Point> Positions { get; }

        /// <summary>
        /// Indices of the triangles in relation to <see cref="Positions"/> and <see cref="Normals"/> (3 indices of each triangle)
        /// </summary>
        public IReadOnlyList<int> TriangleIndices { get; }

        /// <summary>
        /// Normals of the vertices or null if the normals are not defined
        /// </summary>
        public IReadOnlyList<Vector> Normals { get; }

        /// <summary>
        /// Creates the mesh
        /// </summary>
        /// <param name="positions">Positions of the vertices</param>
        /// <param name="triangleIndices">Indices of the triangles (3 indices of each triangle)</param>
        /// <param name="normals">Normal of each vertex or null if the normals are not defined</param>
        public TriangleMesh(IReadOnlyList<Point> positions, IReadOnlyList<int> triangleIndices, IReadOnlyList<Vector> normals = null)
        {
            if (positions == null)
            {
                throw new ArgumentNullException(nameof(positions));
            }

            if (triangleIndices == null)
            {
                throw new ArgumentNullException(nameof(triangleIndices));
            }

            if (triangleIndices.Count % 3 != 0)
            {
                throw new ArgumentException("Triangles of the mesh must be defined by 3 indices", nameof(triangleIndices));
            }

            if (normals != null && normals.Count != positions.Count)
            {
                throw new ArgumentException("Number of normals must be equal to the number of positions", nameof(normals));
            }

            Positions = positions;
            TriangleIndices = triangleIndices;
            Normals = normals;
        }

        /// <summary>
        /// Creates the mesh with all positions multiplied by the factor
        /// </summary>
        /// <param name="factor">Scale factor, must be more than 0</param>
        /// <returns>Scaled mesh or the same mesh if the factor is 1</returns>
        public TriangleMesh Scale(double factor)
        {
            if (!(factor > 0))
            {
                throw new ArgumentOutOfRangeException(nameof(factor));
            }

            if (factor == 1)
            {
                return this;
            }
            else
            {
                return new TriangleMesh(Positions.Select(p => p.Scale(factor)).ToArray(), TriangleIndices, Normals);
            }
        }

        /// <summary>
        /// Creates the transformed mesh
        /// </summary>
        /// <param name="matrix">Transformation matrix</param>
        /// <returns>Transformed mesh</returns>
        /// <remarks>Direction of the triangles is changed if the matrix mirrors the mesh, so the triangles are still directed to the same side</remarks>
        public TriangleMesh Transform(TransformMatrix matrix)
        {
            if (matrix == null)
            {
                throw new ArgumentNullException(nameof(matrix));
            }

            var indices = TriangleIndices;

            if (matrix.Determinant < 0)
            {
                var reversedIndices = indices.ToArray();

                for (var i = 0; i < reversedIndices.Length; i += 3)
                {
                    reversedIndices[i + 1] = indices[i + 2];
                    reversedIndices[i + 2] = indices[i + 1];
                }

                indices = reversedIndices;
            }

            return new TriangleMesh(Positions.Select(p => p.Transform(matrix)).ToArray(), indices,
                Normals?.Select(n => n.Transform(matrix).Normalize()).ToArray());
        }

        /// <summary>
        /// Enumerates the triangles of the mesh
        /// </summary>
        /// <returns>Triangles</returns>
        /// <remarks>Normal of the triangle is the normal of its first vertex. If the normals are not defined it is calculated from the positions</remarks>
        public IEnumerable<TesselationTriangle> EnumerateTriangles()
        {
            for (var i = 0; i < TriangleIndices.Count; i += 3)
            {
                var firstPt = Positions[TriangleIndices[i]];
                var secondPt = Positions[TriangleIndices[i + 1]];
                var thirdPt = Positions[TriangleIndices[i + 2]];

                var normal = Normals != null
                    ? Normals[TriangleIndices[i]]
                    : (firstPt - secondPt).Cross(firstPt - thirdPt).Normalize();

                yield return new TesselationTriangle(normal, firstPt, secondPt, thirdPt);
            }
        }
    }
}
