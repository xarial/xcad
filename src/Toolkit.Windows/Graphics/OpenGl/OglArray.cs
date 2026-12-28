//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Array of the data for drawing
    /// </summary>
    internal class OglArray
    {
        private readonly uint m_Target;
        private readonly Array m_Data;
        private readonly ConditionalWeakTable<OglBufferStorage, OglBuffer> m_Buffers;

        private bool m_IsBufferFailed;

        internal OglArray(uint target, Array data)
        {
            m_Target = target;
            m_Data = data;
            m_Buffers = new ConditionalWeakTable<OglBufferStorage, OglBuffer>();
        }

        /// <summary>
        /// Makes the array available for OpenGL
        /// </summary>
        /// <param name="storage">Storage to keep the copy of the array in the memory of the graphics card or null to use the array directly</param>
        /// <returns>Binding which must be disposed after drawing</returns>
        internal OglArrayBinding Bind(OglBufferStorage storage)
        {
            if (storage != null && TryGetBuffer(storage, out var buffer))
            {
                storage.Bind(m_Target, buffer);

                return new OglArrayBinding(IntPtr.Zero, () => storage.Unbind(m_Target));
            }
            else
            {
                var handle = GCHandle.Alloc(m_Data, GCHandleType.Pinned);

                return new OglArrayBinding(handle.AddrOfPinnedObject(), () => handle.Free());
            }
        }

        private bool TryGetBuffer(OglBufferStorage storage, out OglBuffer buffer)
        {
            if (m_Buffers.TryGetValue(storage, out buffer))
            {
                return true;
            }
            else if (!m_IsBufferFailed && storage.TryCreateBuffer(m_Target, m_Data, out buffer))
            {
                m_Buffers.Add(storage, buffer);
                return true;
            }
            else
            {
                m_IsBufferFailed = true;
                return false;
            }
        }
    }
}
