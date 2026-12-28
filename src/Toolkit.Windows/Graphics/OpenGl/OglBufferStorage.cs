//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Creates and deletes the buffers of the OpenGL context and of all contexts which share the objects with it
    /// </summary>
    /// <remarks>Handle of the closed context can be reused by the application, so the storage is identified by the unique marker stored in its own buffer.
    /// Size of the marker is odd, because the application can create the empty buffer of the common size in the released memory which still has the marker</remarks>
    internal class OglBufferStorage
    {
        private const uint GL_BUFFER_SIZE = 0x8764;
        private const uint GL_STREAM_READ = 0x88E1;
        private const uint GL_STATIC_DRAW = 0x88E4;

        private const int MARKER_SIZE = 61;

        private readonly ConcurrentQueue<uint> m_ReleasedIds;

        private readonly byte[] m_Marker;
        private readonly uint m_MarkerId;

        private OglExtensions m_Extensions;

        /// <summary>
        /// Creates the storage in the current context
        /// </summary>
        /// <param name="extensions">Functions of the current context</param>
        internal OglBufferStorage(OglExtensions extensions)
        {
            m_Extensions = extensions;
            m_ReleasedIds = new ConcurrentQueue<uint>();
            m_Marker = new byte[MARKER_SIZE];
            Guid.NewGuid().ToByteArray().CopyTo(m_Marker, 0);

            TryCreate(Ogl.GL_ARRAY_BUFFER, m_Marker, GL_STREAM_READ, out m_MarkerId);
        }

        /// <summary>
        /// Checks if the buffers of this storage are available in the current context and deletes the buffers which are not used
        /// </summary>
        /// <param name="extensions">Functions of the current context</param>
        /// <returns>True if the storage can be used in the current context</returns>
        internal bool TryActivate(OglExtensions extensions)
        {
            if (HasMarker(extensions))
            {
                m_Extensions = extensions;
                DeleteReleased();

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Copies the data to the memory of the graphics card
        /// </summary>
        /// <param name="target">Type of the buffer</param>
        /// <param name="data">Data to copy</param>
        /// <param name="buffer">Created buffer</param>
        /// <returns>False if there is not enough memory</returns>
        internal bool TryCreateBuffer(uint target, Array data, out OglBuffer buffer)
        {
            if (TryCreate(target, data, GL_STATIC_DRAW, out var id))
            {
                buffer = new OglBuffer(id, this);
                return true;
            }
            else
            {
                buffer = null;
                return false;
            }
        }

        internal void Bind(uint target, OglBuffer buffer) => m_Extensions.BindBuffer.Invoke(target, buffer.Id);

        internal void Unbind(uint target) => m_Extensions.BindBuffer.Invoke(target, 0);

        /// <summary>
        /// Marks the buffer to be deleted when the storage is activated the next time
        /// </summary>
        /// <param name="id">Id of the buffer</param>
        /// <remarks>Can be called from any thread</remarks>
        internal void Release(uint id) => m_ReleasedIds.Enqueue(id);

        private bool TryCreate(uint target, Array data, uint usage, out uint id)
        {
            var ids = new uint[1];
            var size = Buffer.ByteLength(data);
            var actualSize = new int[1];

            m_Extensions.GenBuffers.Invoke(ids.Length, ids);
            id = ids[0];

            var handle = GCHandle.Alloc(data, GCHandleType.Pinned);

            try
            {
                m_Extensions.BindBuffer.Invoke(target, id);
                m_Extensions.BufferData.Invoke(target, new IntPtr(size), handle.AddrOfPinnedObject(), usage);
                m_Extensions.GetBufferParameter.Invoke(target, GL_BUFFER_SIZE, actualSize);
            }
            finally
            {
                m_Extensions.BindBuffer.Invoke(target, 0);
                handle.Free();
            }

            if (actualSize[0] == size)
            {
                return true;
            }
            else
            {
                m_Extensions.DeleteBuffers.Invoke(ids.Length, ids);
                Ogl.glGetError();

                return false;
            }
        }

        private bool HasMarker(OglExtensions extensions)
        {
            if (extensions.IsBuffer.Invoke(m_MarkerId))
            {
                var size = new int[1];
                var marker = new byte[m_Marker.Length];

                extensions.BindBuffer.Invoke(Ogl.GL_ARRAY_BUFFER, m_MarkerId);
                extensions.GetBufferParameter.Invoke(Ogl.GL_ARRAY_BUFFER, GL_BUFFER_SIZE, size);

                if (size[0] == marker.Length)
                {
                    extensions.GetBufferData.Invoke(Ogl.GL_ARRAY_BUFFER, IntPtr.Zero, new IntPtr(marker.Length), marker);
                }

                extensions.BindBuffer.Invoke(Ogl.GL_ARRAY_BUFFER, 0);

                return marker.SequenceEqual(m_Marker);
            }
            else
            {
                return false;
            }
        }

        private void DeleteReleased()
        {
            var ids = new List<uint>();

            while (m_ReleasedIds.TryDequeue(out var id))
            {
                ids.Add(id);
            }

            if (ids.Count > 0)
            {
                m_Extensions.DeleteBuffers.Invoke(ids.Count, ids.ToArray());
            }
        }
    }
}
