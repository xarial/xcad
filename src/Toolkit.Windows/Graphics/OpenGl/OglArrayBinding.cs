//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Access of OpenGL to the <see cref="OglArray"/>
    /// </summary>
    internal class OglArrayBinding : IDisposable
    {
        /// <summary>
        /// Address of the array in the memory or the offset in the bound buffer
        /// </summary>
        internal IntPtr Address { get; }

        private readonly Action m_ReleaseAction;

        internal OglArrayBinding(IntPtr address, Action releaseAction)
        {
            Address = address;
            m_ReleaseAction = releaseAction;
        }

        public void Dispose() => m_ReleaseAction.Invoke();
    }
}
