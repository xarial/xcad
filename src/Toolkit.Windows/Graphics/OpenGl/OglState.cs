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
    /// Prepares the OpenGL context to draw the primitives and restores its state when disposed
    /// </summary>
    internal class OglState : IDisposable
    {
        private const uint GL_MAX_TEXTURE_UNITS = 0x84E2;
        private const uint GL_TEXTURE0 = 0x84C0;
        private const uint GL_TEXTURE_CUBE_MAP = 0x8513;
        private const uint GL_TEXTURE_3D = 0x806F;
        private const uint GL_VERTEX_ARRAY_BINDING = 0x85B5;
        private const uint GL_POINT_SPRITE = 0x8861;
        private const uint GL_MAX_VERTEX_ATTRIBS = 0x8869;
        private const uint GL_ARRAY_BUFFER_BINDING = 0x8894;
        private const uint GL_ELEMENT_ARRAY_BUFFER_BINDING = 0x8895;
        private const uint GL_CURRENT_PROGRAM = 0x8B8D;
        private const uint GL_PROGRAM_PIPELINE_BINDING = 0x825A;

        private const float MESH_OFFSET = 1;

        private static readonly float[] m_NoColor = new float[] { 0, 0, 0, 1 };
        private static readonly float[] m_AmbientLight = new float[] { 0.35f, 0.35f, 0.35f, 1 };
        private static readonly float[] m_DiffuseLight = new float[] { 0.65f, 0.65f, 0.65f, 1 };
        private static readonly float[] m_LightDirection = new float[] { 0, 0, 1, 0 };

        private readonly OglExtensions m_Extensions;

        private readonly uint m_Program;
        private readonly uint m_Pipeline;
        private readonly uint m_VertexArray;
        private readonly uint m_ArrayBuffer;
        private readonly uint m_ElementArrayBuffer;

        internal OglState(OglExtensions extensions)
        {
            m_Extensions = extensions;

            m_Program = Unbind(extensions.UseProgram, GL_CURRENT_PROGRAM);
            m_Pipeline = Unbind(extensions.BindProgramPipeline, GL_PROGRAM_PIPELINE_BINDING);
            m_VertexArray = Unbind(extensions.BindVertexArray, GL_VERTEX_ARRAY_BINDING);

            Ogl.glPushAttrib(Ogl.GL_ALL_ATTRIB_BITS);
            Ogl.glPushClientAttrib(Ogl.GL_CLIENT_ALL_ATTRIB_BITS);

            if (extensions.BindBuffer != null)
            {
                m_ArrayBuffer = (uint)Ogl.GetInteger(GL_ARRAY_BUFFER_BINDING);
                m_ElementArrayBuffer = (uint)Ogl.GetInteger(GL_ELEMENT_ARRAY_BUFFER_BINDING);

                extensions.BindBuffer.Invoke(Ogl.GL_ARRAY_BUFFER, 0);
                extensions.BindBuffer.Invoke(Ogl.GL_ELEMENT_ARRAY_BUFFER, 0);
            }

            DisableArrays();
            DisableTextures();
            InitRasterization();
            InitLight();
        }

        public void Dispose()
        {
            if (m_Extensions.BindBuffer != null)
            {
                m_Extensions.BindBuffer.Invoke(Ogl.GL_ARRAY_BUFFER, m_ArrayBuffer);
                m_Extensions.BindBuffer.Invoke(Ogl.GL_ELEMENT_ARRAY_BUFFER, m_ElementArrayBuffer);
            }

            Ogl.glPopClientAttrib();
            Ogl.glPopAttrib();

            m_Extensions.BindVertexArray?.Invoke(m_VertexArray);
            m_Extensions.BindProgramPipeline?.Invoke(m_Pipeline);
            m_Extensions.UseProgram?.Invoke(m_Program);
        }

        private static uint Unbind(OglExtensions.BindObjectDelegate bindFunc, uint bindingName)
        {
            if (bindFunc != null)
            {
                var id = (uint)Ogl.GetInteger(bindingName);
                bindFunc.Invoke(0);

                return id;
            }
            else
            {
                return 0;
            }
        }

        private void DisableArrays()
        {
            foreach (var array in new uint[] { Ogl.GL_NORMAL_ARRAY, Ogl.GL_COLOR_ARRAY, Ogl.GL_INDEX_ARRAY, Ogl.GL_TEXTURE_COORD_ARRAY, Ogl.GL_EDGE_FLAG_ARRAY })
            {
                Ogl.glDisableClientState(array);
            }

            if (m_Extensions.DisableVertexAttribArray != null)
            {
                var count = Ogl.GetInteger(GL_MAX_VERTEX_ATTRIBS);

                for (uint i = 0; i < count; i++)
                {
                    m_Extensions.DisableVertexAttribArray.Invoke(i);
                }
            }

            Ogl.glEnableClientState(Ogl.GL_VERTEX_ARRAY);
        }

        private void DisableTextures()
        {
            if (m_Extensions.ActiveTexture != null)
            {
                var count = Ogl.GetInteger(GL_MAX_TEXTURE_UNITS);

                for (uint i = 0; i < count; i++)
                {
                    m_Extensions.ActiveTexture.Invoke(GL_TEXTURE0 + i);

                    Ogl.glDisable(Ogl.GL_TEXTURE_1D);
                    Ogl.glDisable(Ogl.GL_TEXTURE_2D);
                    Ogl.glDisable(GL_TEXTURE_3D);
                    Ogl.glDisable(GL_TEXTURE_CUBE_MAP);
                }

                Ogl.glDisable(GL_POINT_SPRITE);
            }
            else
            {
                Ogl.glDisable(Ogl.GL_TEXTURE_1D);
                Ogl.glDisable(Ogl.GL_TEXTURE_2D);
            }
        }

        private static void InitRasterization()
        {
            foreach (var cap in new uint[] { Ogl.GL_CULL_FACE, Ogl.GL_FOG, Ogl.GL_STENCIL_TEST, Ogl.GL_ALPHA_TEST, Ogl.GL_COLOR_LOGIC_OP, Ogl.GL_LINE_STIPPLE })
            {
                Ogl.glDisable(cap);
            }

            foreach (var cap in new uint[] { Ogl.GL_DEPTH_TEST, Ogl.GL_BLEND, Ogl.GL_POINT_SMOOTH, Ogl.GL_LINE_SMOOTH, Ogl.GL_POLYGON_OFFSET_FILL })
            {
                Ogl.glEnable(cap);
            }

            Ogl.glDepthFunc(Ogl.GL_LEQUAL);
            Ogl.glBlendFunc(Ogl.GL_SRC_ALPHA, Ogl.GL_ONE_MINUS_SRC_ALPHA);
            Ogl.glColorMask(true, true, true, true);
            Ogl.glPolygonMode(Ogl.GL_FRONT_AND_BACK, Ogl.GL_FILL);
            Ogl.glPolygonOffset(MESH_OFFSET, MESH_OFFSET);
            Ogl.glShadeModel(Ogl.GL_SMOOTH);
            Ogl.glFrontFace(Ogl.GL_CCW);
        }

        private static void InitLight()
        {
            var count = Ogl.GetInteger(Ogl.GL_MAX_LIGHTS);

            for (uint i = 1; i < count; i++)
            {
                Ogl.glDisable(Ogl.GL_LIGHT0 + i);
            }

            Ogl.glMatrixMode(Ogl.GL_MODELVIEW);
            Ogl.glPushMatrix();
            Ogl.glLoadIdentity();
            Ogl.glLightfv(Ogl.GL_LIGHT0, Ogl.GL_POSITION, m_LightDirection);
            Ogl.glPopMatrix();

            Ogl.glLightfv(Ogl.GL_LIGHT0, Ogl.GL_AMBIENT, m_AmbientLight);
            Ogl.glLightfv(Ogl.GL_LIGHT0, Ogl.GL_DIFFUSE, m_DiffuseLight);
            Ogl.glLightfv(Ogl.GL_LIGHT0, Ogl.GL_SPECULAR, m_NoColor);
            Ogl.glEnable(Ogl.GL_LIGHT0);

            Ogl.glLightModelfv(Ogl.GL_LIGHT_MODEL_AMBIENT, m_NoColor);
            Ogl.glLightModeli(Ogl.GL_LIGHT_MODEL_TWO_SIDE, 1);

            Ogl.glMaterialfv(Ogl.GL_FRONT_AND_BACK, Ogl.GL_SPECULAR, m_NoColor);
            Ogl.glMaterialfv(Ogl.GL_FRONT_AND_BACK, Ogl.GL_EMISSION, m_NoColor);
            Ogl.glColorMaterial(Ogl.GL_FRONT_AND_BACK, Ogl.GL_AMBIENT_AND_DIFFUSE);
            Ogl.glEnable(Ogl.GL_COLOR_MATERIAL);
            Ogl.glEnable(Ogl.GL_NORMALIZE);
        }
    }
}
