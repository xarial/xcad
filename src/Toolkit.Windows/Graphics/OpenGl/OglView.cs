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
    /// View of the current OpenGL context
    /// </summary>
    internal class OglView
    {
        private const int MATRIX_SIZE = 4;

        /// <summary>
        /// Reads the view of the current context
        /// </summary>
        /// <param name="bufferStorage">Storage of the buffers of this context or null if the buffers are not supported</param>
        internal static OglView FromCurrentContext(OglBufferStorage bufferStorage) => new OglView(bufferStorage);

        /// <summary>
        /// Storage of the buffers of this context or null if the buffers are not supported
        /// </summary>
        internal OglBufferStorage BufferStorage { get; }

        /// <summary>
        /// Width of the view in pixels
        /// </summary>
        internal int Width => m_Viewport[2];

        /// <summary>
        /// Height of the view in pixels
        /// </summary>
        internal int Height => m_Viewport[3];

        /// <summary>
        /// Depth of the nearest visible point
        /// </summary>
        internal double NearDepth => m_DepthRange[0];

        /// <summary>
        /// Depth of the farthest visible point
        /// </summary>
        internal double FarDepth => m_DepthRange[1];

        private readonly double[] m_ModelViewMatrix;
        private readonly double[] m_ProjectionMatrix;
        private readonly double[] m_DepthRange;
        private readonly int[] m_Viewport;
        private readonly IReadOnlyDictionary<uint, double[]> m_ClipPlanes;

        private OglView(OglBufferStorage bufferStorage)
        {
            BufferStorage = bufferStorage;

            m_ModelViewMatrix = new double[MATRIX_SIZE * MATRIX_SIZE];
            m_ProjectionMatrix = new double[MATRIX_SIZE * MATRIX_SIZE];
            m_DepthRange = new double[2];
            m_Viewport = new int[4];

            Ogl.glGetDoublev(Ogl.GL_MODELVIEW_MATRIX, m_ModelViewMatrix);
            Ogl.glGetDoublev(Ogl.GL_PROJECTION_MATRIX, m_ProjectionMatrix);
            Ogl.glGetDoublev(Ogl.GL_DEPTH_RANGE, m_DepthRange);
            Ogl.glGetIntegerv(Ogl.GL_VIEWPORT, m_Viewport);

            m_ClipPlanes = GetClipPlanes();
        }

        /// <summary>
        /// Projects the point to the view
        /// </summary>
        /// <param name="point">Point in the coordinate system of the model</param>
        /// <param name="position">Position of the point in the view</param>
        /// <returns>True if the point is in front of the viewer and is not hidden by the clipping plane</returns>
        internal bool TryProject(Point point, out OglViewPosition position)
        {
            var eyePt = Multiply(m_ModelViewMatrix, new double[] { point.X, point.Y, point.Z, 1 });
            var clipPt = Multiply(m_ProjectionMatrix, eyePt);

            var w = clipPt[3];

            if (w > 0 && m_ClipPlanes.Values.All(p => p.Zip(eyePt, (a, b) => a * b).Sum() >= 0))
            {
                position = new OglViewPosition(clipPt[0] / w, clipPt[1] / w, clipPt[2] / w, w);
                return true;
            }
            else
            {
                position = default;
                return false;
            }
        }

        /// <summary>
        /// Changes the coordinate system from the model to the view, where visible coordinates are from -1 to 1
        /// </summary>
        internal void BeginViewCoordinates()
        {
            Ogl.glMatrixMode(Ogl.GL_PROJECTION);
            Ogl.glLoadIdentity();
            Ogl.glMatrixMode(Ogl.GL_MODELVIEW);
            Ogl.glLoadIdentity();

            foreach (var plane in m_ClipPlanes.Keys)
            {
                Ogl.glDisable(plane);
            }
        }

        /// <summary>
        /// Restores the coordinate system of the model
        /// </summary>
        internal void EndViewCoordinates()
        {
            foreach (var plane in m_ClipPlanes.Keys)
            {
                Ogl.glEnable(plane);
            }

            Ogl.glMatrixMode(Ogl.GL_PROJECTION);
            Ogl.glLoadMatrixd(m_ProjectionMatrix);
            Ogl.glMatrixMode(Ogl.GL_MODELVIEW);
            Ogl.glLoadMatrixd(m_ModelViewMatrix);
        }

        private static IReadOnlyDictionary<uint, double[]> GetClipPlanes()
        {
            var planes = new Dictionary<uint, double[]>();
            var count = Ogl.GetInteger(Ogl.GL_MAX_CLIP_PLANES);

            for (uint i = 0; i < count; i++)
            {
                var plane = Ogl.GL_CLIP_PLANE0 + i;

                if (Ogl.glIsEnabled(plane))
                {
                    var equation = new double[4];
                    Ogl.glGetClipPlane(plane, equation);
                    planes.Add(plane, equation);
                }
            }

            return planes;
        }

        private static double[] Multiply(double[] matrix, double[] vector)
        {
            var result = new double[MATRIX_SIZE];

            for (var row = 0; row < MATRIX_SIZE; row++)
            {
                for (var column = 0; column < MATRIX_SIZE; column++)
                {
                    result[row] += matrix[column * MATRIX_SIZE + row] * vector[column];
                }
            }

            return result;
        }
    }
}
