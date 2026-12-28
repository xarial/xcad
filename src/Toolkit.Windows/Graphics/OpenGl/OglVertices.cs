//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Vertices of the primitive
    /// </summary>
    /// <remarks>Coordinates are relative to the first vertex, so the graphics which is far from the origin is drawn without losing the precision</remarks>
    internal class OglVertices
    {
        private const int COORDINATES_COUNT = 3;

        internal int Count { get; }

        private readonly Point m_Origin;
        private readonly OglArray m_Coordinates;
        private readonly OglArray m_Normals;

        internal OglVertices(IReadOnlyList<Point> points, IReadOnlyList<Vector> normals)
        {
            Count = points.Count;

            m_Origin = points.Count > 0 ? points[0] : default;

            var coords = new float[points.Count * COORDINATES_COUNT];

            for (var i = 0; i < points.Count; i++)
            {
                coords[i * COORDINATES_COUNT] = (float)(points[i].X - m_Origin.X);
                coords[i * COORDINATES_COUNT + 1] = (float)(points[i].Y - m_Origin.Y);
                coords[i * COORDINATES_COUNT + 2] = (float)(points[i].Z - m_Origin.Z);
            }

            m_Coordinates = new OglArray(Ogl.GL_ARRAY_BUFFER, coords);

            if (normals != null)
            {
                var normalCoords = new float[normals.Count * COORDINATES_COUNT];

                for (var i = 0; i < normals.Count; i++)
                {
                    normalCoords[i * COORDINATES_COUNT] = (float)normals[i].X;
                    normalCoords[i * COORDINATES_COUNT + 1] = (float)normals[i].Y;
                    normalCoords[i * COORDINATES_COUNT + 2] = (float)normals[i].Z;
                }

                m_Normals = new OglArray(Ogl.GL_ARRAY_BUFFER, normalCoords);
            }
        }

        /// <summary>
        /// Draws the vertices
        /// </summary>
        /// <param name="drawAction">Action which draws the current vertices</param>
        /// <param name="storage">Storage to keep the vertices in the memory of the graphics card or null to send the vertices every time</param>
        internal void Draw(Action drawAction, OglBufferStorage storage = null)
        {
            Ogl.glPushMatrix();

            try
            {
                Ogl.glTranslated(m_Origin.X, m_Origin.Y, m_Origin.Z);

                using (var coords = m_Coordinates.Bind(storage))
                {
                    Ogl.glVertexPointer(COORDINATES_COUNT, Ogl.GL_FLOAT, 0, coords.Address);

                    using (var normals = m_Normals?.Bind(storage))
                    {
                        if (normals != null)
                        {
                            Ogl.glEnableClientState(Ogl.GL_NORMAL_ARRAY);
                            Ogl.glNormalPointer(Ogl.GL_FLOAT, 0, normals.Address);
                        }

                        drawAction.Invoke();
                    }
                }
            }
            finally
            {
                Ogl.glDisableClientState(Ogl.GL_NORMAL_ARRAY);
                Ogl.glPopMatrix();
            }
        }
    }
}
