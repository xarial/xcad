//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Data in the memory of the graphics card
    /// </summary>
    /// <remarks>Memory is released by <see cref="OglBufferStorage"/> after this object is collected</remarks>
    internal class OglBuffer
    {
        internal uint Id { get; }

        private readonly OglBufferStorage m_Storage;

        internal OglBuffer(uint id, OglBufferStorage storage)
        {
            Id = id;
            m_Storage = storage;
        }

        ~OglBuffer() => m_Storage.Release(Id);
    }
}
