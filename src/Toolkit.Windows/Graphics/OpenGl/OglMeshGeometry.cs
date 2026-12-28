//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Collections.Generic;
using System.Linq;
using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Data of the mesh prepared for drawing
    /// </summary>
    internal class OglMeshGeometry
    {
        private readonly OglVertices m_Vertices;
        private readonly OglArray m_Indices;
        private readonly int m_IndicesCount;

        private bool m_IsDrawn;

        internal OglMeshGeometry(TriangleMesh mesh)
        {
            if (mesh.Normals != null)
            {
                m_Vertices = new OglVertices(mesh.Positions, mesh.Normals);
                m_Indices = new OglArray(Ogl.GL_ELEMENT_ARRAY_BUFFER, mesh.TriangleIndices.ToArray());
                m_IndicesCount = mesh.TriangleIndices.Count;
            }
            else
            {
                m_Vertices = CreateFlatTriangles(mesh);
            }
        }

        /// <summary>
        /// Draws the mesh
        /// </summary>
        /// <param name="storage">Storage of the buffers or null if the buffers are not supported</param>
        /// <remarks>Buffers are only created when the mesh is drawn again, so the meshes which are changed in every redraw do not fill the memory of the graphics card</remarks>
        internal void Draw(OglBufferStorage storage)
        {
            var bufferStorage = m_IsDrawn ? storage : null;

            m_Vertices.Draw(() => DrawTriangles(bufferStorage), bufferStorage);

            m_IsDrawn = true;
        }

        private void DrawTriangles(OglBufferStorage storage)
        {
            if (m_Indices != null)
            {
                using (var indices = m_Indices.Bind(storage))
                {
                    Ogl.glDrawElements(Ogl.GL_TRIANGLES, m_IndicesCount, Ogl.GL_UNSIGNED_INT, indices.Address);
                }
            }
            else
            {
                Ogl.glDrawArrays(Ogl.GL_TRIANGLES, 0, m_Vertices.Count);
            }
        }

        private static OglVertices CreateFlatTriangles(TriangleMesh mesh)
        {
            var points = new List<Point>(mesh.TriangleIndices.Count);
            var normals = new List<Vector>(mesh.TriangleIndices.Count);

            foreach (var triangle in mesh.EnumerateTriangles())
            {
                points.AddRange(new Point[] { triangle.FirstPoint, triangle.SecondPoint, triangle.ThirdPoint });
                normals.AddRange(new Vector[] { triangle.Normal, triangle.Normal, triangle.Normal });
            }

            return new OglVertices(points, normals);
        }
    }
}
