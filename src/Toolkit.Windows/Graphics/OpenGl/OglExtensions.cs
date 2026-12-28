//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Runtime.InteropServices;
using Xarial.XCad.Toolkit.Windows.Graphics.OpenGl.Exceptions;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Functions of the OpenGL context which are newer than OpenGL 1.1
    /// </summary>
    /// <remarks>Functions are null if they are not available in the context</remarks>
    internal class OglExtensions
    {
        internal delegate void BindObjectDelegate(uint id);

        internal delegate void BindBufferDelegate(uint target, uint id);

        internal delegate void ManageBuffersDelegate(int count, [In, Out] uint[] ids);

        internal delegate void BufferDataDelegate(uint target, IntPtr size, IntPtr data, uint usage);

        internal delegate void GetBufferParameterDelegate(uint target, uint name, [Out] int[] values);

        internal delegate void GetBufferDataDelegate(uint target, IntPtr offset, IntPtr size, [Out] byte[] data);

        [return: MarshalAs(UnmanagedType.U1)]
        internal delegate bool IsBufferDelegate(uint id);

        internal delegate void ActiveTextureDelegate(uint texture);

        internal delegate void DisableVertexAttribArrayDelegate(uint index);

        private const uint GL_CONTEXT_PROFILE_MASK = 0x9126;
        private const int GL_CONTEXT_CORE_PROFILE_BIT = 0x0001;

        private static readonly Version m_ProfilesVersion = new Version(3, 2);

        /// <summary>
        /// Finds the functions of the current context
        /// </summary>
        internal static OglExtensions FromCurrentContext()
        {
            if (IsCoreProfile())
            {
                throw new OglCoreProfileNotSupportedException();
            }

            return new OglExtensions();
        }

        internal BindObjectDelegate UseProgram { get; }

        internal BindObjectDelegate BindProgramPipeline { get; }

        internal BindObjectDelegate BindVertexArray { get; }

        internal BindBufferDelegate BindBuffer { get; }

        internal ManageBuffersDelegate GenBuffers { get; }

        internal ManageBuffersDelegate DeleteBuffers { get; }

        internal BufferDataDelegate BufferData { get; }

        internal GetBufferParameterDelegate GetBufferParameter { get; }

        internal GetBufferDataDelegate GetBufferData { get; }

        internal IsBufferDelegate IsBuffer { get; }

        /// <summary>
        /// True if the data can be stored in the memory of the graphics card
        /// </summary>
        internal bool SupportsBuffers => BindBuffer != null && GenBuffers != null && DeleteBuffers != null && BufferData != null
            && GetBufferParameter != null && GetBufferData != null && IsBuffer != null;

        internal ActiveTextureDelegate ActiveTexture { get; }

        internal DisableVertexAttribArrayDelegate DisableVertexAttribArray { get; }

        private OglExtensions()
        {
            UseProgram = FindFunction<BindObjectDelegate>("glUseProgram");
            BindProgramPipeline = FindFunction<BindObjectDelegate>("glBindProgramPipeline");
            BindVertexArray = FindFunction<BindObjectDelegate>("glBindVertexArray");
            BindBuffer = FindFunction<BindBufferDelegate>("glBindBuffer");
            GenBuffers = FindFunction<ManageBuffersDelegate>("glGenBuffers");
            DeleteBuffers = FindFunction<ManageBuffersDelegate>("glDeleteBuffers");
            BufferData = FindFunction<BufferDataDelegate>("glBufferData");
            GetBufferParameter = FindFunction<GetBufferParameterDelegate>("glGetBufferParameteriv");
            GetBufferData = FindFunction<GetBufferDataDelegate>("glGetBufferSubData");
            IsBuffer = FindFunction<IsBufferDelegate>("glIsBuffer");
            ActiveTexture = FindFunction<ActiveTextureDelegate>("glActiveTexture");
            DisableVertexAttribArray = FindFunction<DisableVertexAttribArrayDelegate>("glDisableVertexAttribArray");
        }

        private static bool IsCoreProfile()
        {
            var version = Marshal.PtrToStringAnsi(Ogl.glGetString(Ogl.GL_VERSION)) ?? "";

            return Version.TryParse(version.Split(' ')[0], out var number)
                && number >= m_ProfilesVersion
                && (Ogl.GetInteger(GL_CONTEXT_PROFILE_MASK) & GL_CONTEXT_CORE_PROFILE_BIT) != 0;
        }

        private static TFunction FindFunction<TFunction>(string name)
            where TFunction : Delegate
        {
            var address = Ogl.wglGetProcAddress(name);

            switch (address.ToInt64())
            {
                case -1:
                case 0:
                case 1:
                case 2:
                case 3:
                    return null;

                default:
                    return Marshal.GetDelegateForFunctionPointer<TFunction>(address);
            }
        }
    }
}
