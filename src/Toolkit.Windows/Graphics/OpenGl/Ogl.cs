//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Runtime.InteropServices;

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Functions and constants of OpenGL 1.1 which are available in Windows
    /// </summary>
    internal static class Ogl
    {
        private const string OPENGL_LIB = "opengl32.dll";

        internal const uint GL_LINE_STRIP = 0x0003;
        internal const uint GL_TRIANGLES = 0x0004;
        internal const uint GL_POINTS = 0x0000;

        internal const uint GL_LEQUAL = 0x0203;
        internal const uint GL_SRC_ALPHA = 0x0302;
        internal const uint GL_ONE_MINUS_SRC_ALPHA = 0x0303;
        internal const uint GL_FRONT_AND_BACK = 0x0408;
        internal const uint GL_CCW = 0x0901;

        internal const uint GL_POINT_SMOOTH = 0x0B10;
        internal const uint GL_LINE_SMOOTH = 0x0B20;
        internal const uint GL_LINE_STIPPLE = 0x0B24;
        internal const uint GL_CULL_FACE = 0x0B44;
        internal const uint GL_LIGHTING = 0x0B50;
        internal const uint GL_LIGHT_MODEL_TWO_SIDE = 0x0B52;
        internal const uint GL_LIGHT_MODEL_AMBIENT = 0x0B53;
        internal const uint GL_COLOR_MATERIAL = 0x0B57;
        internal const uint GL_FOG = 0x0B60;
        internal const uint GL_DEPTH_RANGE = 0x0B70;
        internal const uint GL_DEPTH_TEST = 0x0B71;
        internal const uint GL_STENCIL_TEST = 0x0B90;
        internal const uint GL_NORMALIZE = 0x0BA1;
        internal const uint GL_VIEWPORT = 0x0BA2;
        internal const uint GL_MODELVIEW_MATRIX = 0x0BA6;
        internal const uint GL_PROJECTION_MATRIX = 0x0BA7;
        internal const uint GL_ALPHA_TEST = 0x0BC0;
        internal const uint GL_BLEND = 0x0BE2;
        internal const uint GL_COLOR_LOGIC_OP = 0x0BF2;
        internal const uint GL_MAX_CLIP_PLANES = 0x0D32;
        internal const uint GL_TEXTURE_1D = 0x0DE0;
        internal const uint GL_TEXTURE_2D = 0x0DE1;

        internal const uint GL_AMBIENT = 0x1200;
        internal const uint GL_DIFFUSE = 0x1201;
        internal const uint GL_SPECULAR = 0x1202;
        internal const uint GL_POSITION = 0x1203;
        internal const uint GL_EMISSION = 0x1600;
        internal const uint GL_AMBIENT_AND_DIFFUSE = 0x1602;

        internal const uint GL_UNSIGNED_INT = 0x1405;
        internal const uint GL_FLOAT = 0x1406;
        internal const uint GL_MODELVIEW = 0x1700;
        internal const uint GL_PROJECTION = 0x1701;
        internal const uint GL_FILL = 0x1B02;
        internal const uint GL_SMOOTH = 0x1D01;
        internal const uint GL_VERSION = 0x1F02;
        internal const uint GL_CLIP_PLANE0 = 0x3000;
        internal const uint GL_LIGHT0 = 0x4000;
        internal const uint GL_MAX_LIGHTS = 0x0D31;
        internal const uint GL_POLYGON_OFFSET_FILL = 0x8037;

        internal const uint GL_VERTEX_ARRAY = 0x8074;
        internal const uint GL_NORMAL_ARRAY = 0x8075;
        internal const uint GL_COLOR_ARRAY = 0x8076;
        internal const uint GL_INDEX_ARRAY = 0x8077;
        internal const uint GL_TEXTURE_COORD_ARRAY = 0x8078;
        internal const uint GL_EDGE_FLAG_ARRAY = 0x8079;

        internal const uint GL_ARRAY_BUFFER = 0x8892;
        internal const uint GL_ELEMENT_ARRAY_BUFFER = 0x8893;

        internal const uint GL_ALL_ATTRIB_BITS = 0x000FFFFF;
        internal const uint GL_CLIENT_ALL_ATTRIB_BITS = 0xFFFFFFFF;

        [DllImport(OPENGL_LIB)]
        internal static extern IntPtr wglGetCurrentContext();

        [DllImport(OPENGL_LIB, CharSet = CharSet.Ansi, ExactSpelling = true)]
        internal static extern IntPtr wglGetProcAddress(string name);

        [DllImport(OPENGL_LIB)]
        internal static extern uint glGetError();

        [DllImport(OPENGL_LIB)]
        internal static extern IntPtr glGetString(uint name);

        [DllImport(OPENGL_LIB)]
        internal static extern void glGetIntegerv(uint name, [Out] int[] values);

        [DllImport(OPENGL_LIB)]
        internal static extern void glGetDoublev(uint name, [Out] double[] values);

        [DllImport(OPENGL_LIB)]
        internal static extern void glGetClipPlane(uint plane, [Out] double[] equation);

        [DllImport(OPENGL_LIB)]
        [return: MarshalAs(UnmanagedType.U1)]
        internal static extern bool glIsEnabled(uint cap);

        [DllImport(OPENGL_LIB)]
        internal static extern void glEnable(uint cap);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDisable(uint cap);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPushAttrib(uint mask);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPopAttrib();

        [DllImport(OPENGL_LIB)]
        internal static extern void glPushClientAttrib(uint mask);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPopClientAttrib();

        [DllImport(OPENGL_LIB)]
        internal static extern void glEnableClientState(uint array);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDisableClientState(uint array);

        [DllImport(OPENGL_LIB)]
        internal static extern void glVertexPointer(int size, uint type, int stride, IntPtr pointer);

        [DllImport(OPENGL_LIB)]
        internal static extern void glNormalPointer(uint type, int stride, IntPtr pointer);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDrawArrays(uint mode, int first, int count);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDrawElements(uint mode, int count, uint type, IntPtr indices);

        [DllImport(OPENGL_LIB)]
        internal static extern void glMatrixMode(uint mode);

        [DllImport(OPENGL_LIB)]
        internal static extern void glLoadIdentity();

        [DllImport(OPENGL_LIB)]
        internal static extern void glLoadMatrixd(double[] matrix);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPushMatrix();

        [DllImport(OPENGL_LIB)]
        internal static extern void glPopMatrix();

        [DllImport(OPENGL_LIB)]
        internal static extern void glTranslated(double x, double y, double z);

        [DllImport(OPENGL_LIB)]
        internal static extern void glColor4ub(byte red, byte green, byte blue, byte alpha);

        [DllImport(OPENGL_LIB)]
        internal static extern void glColorMask([MarshalAs(UnmanagedType.U1)] bool red, [MarshalAs(UnmanagedType.U1)] bool green,
            [MarshalAs(UnmanagedType.U1)] bool blue, [MarshalAs(UnmanagedType.U1)] bool alpha);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPointSize(float size);

        [DllImport(OPENGL_LIB)]
        internal static extern void glLineWidth(float width);

        [DllImport(OPENGL_LIB)]
        internal static extern void glLineStipple(int factor, ushort pattern);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPolygonMode(uint face, uint mode);

        [DllImport(OPENGL_LIB)]
        internal static extern void glPolygonOffset(float factor, float units);

        [DllImport(OPENGL_LIB)]
        internal static extern void glShadeModel(uint mode);

        [DllImport(OPENGL_LIB)]
        internal static extern void glFrontFace(uint mode);

        [DllImport(OPENGL_LIB)]
        internal static extern void glBlendFunc(uint source, uint destination);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDepthFunc(uint func);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDepthMask([MarshalAs(UnmanagedType.U1)] bool isEnabled);

        [DllImport(OPENGL_LIB)]
        internal static extern void glDepthRange(double near, double far);

        [DllImport(OPENGL_LIB)]
        internal static extern void glLightfv(uint light, uint name, float[] values);

        [DllImport(OPENGL_LIB)]
        internal static extern void glLightModelfv(uint name, float[] values);

        [DllImport(OPENGL_LIB)]
        internal static extern void glLightModeli(uint name, int value);

        [DllImport(OPENGL_LIB)]
        internal static extern void glColorMaterial(uint face, uint mode);

        [DllImport(OPENGL_LIB)]
        internal static extern void glMaterialfv(uint face, uint name, float[] values);

        [DllImport(OPENGL_LIB)]
        internal static extern void glVertex3d(double x, double y, double z);

        [DllImport(OPENGL_LIB)]
        internal static extern void glBegin(uint mode);

        [DllImport(OPENGL_LIB)]
        internal static extern void glEnd();

        internal static int GetInteger(uint name)
        {
            var values = new int[1];
            glGetIntegerv(name, values);

            return values[0];
        }

        internal static void SetEnabled(uint cap, bool isEnabled)
        {
            if (isEnabled)
            {
                glEnable(cap);
            }
            else
            {
                glDisable(cap);
            }
        }
    }
}
