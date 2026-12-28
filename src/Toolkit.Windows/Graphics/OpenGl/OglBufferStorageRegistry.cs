//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Buffer storages of all OpenGL contexts of the current thread
    /// </summary>
    /// <remarks>Registry is shared by all documents, so the buffers of the closed document are deleted when another document is drawn in the contexts which share the objects</remarks>
    internal class OglBufferStorageRegistry
    {
        [ThreadStatic]
        private static OglBufferStorageRegistry m_Current;

        internal static OglBufferStorageRegistry Current => m_Current ?? (m_Current = new OglBufferStorageRegistry());

        private readonly Dictionary<IntPtr, OglBufferStorage> m_Storages;

        private OglBufferStorageRegistry()
        {
            m_Storages = new Dictionary<IntPtr, OglBufferStorage>();
        }

        /// <summary>
        /// Finds or creates the storage of the current context
        /// </summary>
        /// <param name="context">Handle of the current context</param>
        /// <param name="extensions">Functions of the current context</param>
        /// <returns>Storage or null if the buffers are not supported</returns>
        internal OglBufferStorage GetStorage(IntPtr context, OglExtensions extensions)
        {
            if (extensions.SupportsBuffers)
            {
                if (m_Storages.TryGetValue(context, out var storage) && storage.TryActivate(extensions))
                {
                    return storage;
                }
                else
                {
                    storage = m_Storages.Values.Distinct().FirstOrDefault(s => s.TryActivate(extensions))
                        ?? new OglBufferStorage(extensions);

                    m_Storages[context] = storage;

                    return storage.TryActivate(extensions) ? storage : null;
                }
            }
            else
            {
                return null;
            }
        }
    }
}
