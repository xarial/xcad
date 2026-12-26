//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Geometry
{
    /// <summary>
    /// Body represented by the mesh instead of the faces and edges
    /// </summary>
    public interface IXMeshBody : IXBody
    {
        /// <summary>
        /// Mesh of the body in meters
        /// </summary>
        TriangleMesh Mesh { get; }
    }
}
