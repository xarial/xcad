//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry.Structures;

namespace Xarial.XCad.Geometry.Primitives
{
    /// <summary>
    /// Primitive created from the existing mesh
    /// </summary>
    public interface IXMeshPrimitive : IXPrimitive
    {
        /// <summary>
        /// Mesh of the body in meters
        /// </summary>
        TriangleMesh Mesh { get; set; }
    }
}
