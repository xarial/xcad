//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Geometry.Primitives;

namespace Xarial.XCad.Geometry
{
    /// <summary>
    /// Builds solid geometry
    /// </summary>
    public interface IXSolidGeometryBuilder : IX3DGeometryBuilder
    {
    }

    /// <summary>
    /// Additional methods for <see cref="IXSolidGeometryBuilder"/>
    /// </summary>
    public static class XSolidGeometryBuilderExtension
    {
        /// <summary>
        /// Creates a template of the solid from the thickened sheet body
        /// </summary>
        /// <returns>Thicken template</returns>
        public static IXThicken PreCreateThicken(this IXSolidGeometryBuilder geomBuilder) => geomBuilder.PreCreate<IXThicken>();

        /// <summary>
        /// Creates a template of the solid with the rounded edges
        /// </summary>
        /// <returns>Fillet template</returns>
        public static IXFillet PreCreateFillet(this IXSolidGeometryBuilder geomBuilder) => geomBuilder.PreCreate<IXFillet>();
    }
}
