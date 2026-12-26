//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Geometry.Surfaces
{
    /// <summary>
    /// Surface which has the mesh
    /// </summary>
    public interface IXMeshSurface : IXSurface
    {
        /// <summary>
        /// Open mesh of the surface in meters
        /// </summary>
        TriangleMesh Mesh { get; }
    }
}
