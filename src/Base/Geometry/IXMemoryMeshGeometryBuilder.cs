//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Geometry
{
    /// <summary>
    /// Geometry builder which creates the bodies as the meshes
    /// </summary>
    /// <remarks>Curves and surfaces are exact, only the bodies are approximated.
    /// All created bodies are <see cref="IXMeshBody"/>, surfaces are <see cref="Surfaces.IXMeshSurface"/>.
    /// Size of the triangles is defined by <see cref="Services.IMemoryGeometryBuilderToleranceProvider.MaxEdgeLength"/></remarks>
    public interface IXMemoryMeshGeometryBuilder : IXMemoryGeometryBuilder
    {
    }
}
