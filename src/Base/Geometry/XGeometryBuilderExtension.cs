//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Linq;
using Xarial.XCad.Base;
using Xarial.XCad.Geometry.Curves;
using Xarial.XCad.Geometry.Primitives;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Geometry.Wires;

namespace Xarial.XCad.Geometry
{
    /// <summary>
    /// Additional methods for <see cref="IXGeometryBuilder"/>
    /// </summary>
    public static class XGeometryBuilderExtension
    {
        /// <summary>
        /// Creates region from the specified list of segments
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="segments">Segments</param>
        /// <returns>Created region</returns>
        public static IXPlanarRegion CreateRegionFromSegments(this IXGeometryBuilder builder, params IXSegment[] segments) 
        {
            var region = builder.PreCreatePlanarRegion();

            var loop = builder.WireBuilder.PreCreateLoop();
            loop.Segments = segments;
            loop.Commit();

            region.OuterLoop = loop;
            region.Commit();

            return region;
        }

        /// <summary>
        /// Creates a box body from the specified parameters
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="center">Center of the box base face</param>
        /// <param name="dir">Direction of the box</param>
        /// <param name="refDir">Reference direction of the box base face (this is the vector perpendicular to 'dir'</param>
        /// <param name="width">Width of the box. This size is parallel to 'refDir' vector</param>
        /// <param name="length">Length of the box</param>
        /// <param name="height">Height of the box. THis size is parallel to 'dir' vector</param>
        /// <returns>Box extrusion</returns>
        public static IXExtrusion CreateSolidBox(this IXGeometryBuilder builder, Point center, Vector dir, Vector refDir,
            double width, double length, double height)
        {
            var secondRefDir = dir.Cross(refDir);

            var polyline = builder.WireBuilder.PreCreatePolyline();
            polyline.Points = new Point[]
            {
                center.Move(refDir, width / 2).Move(secondRefDir, length / 2),
                center.Move(refDir * -1, width / 2).Move(secondRefDir, length / 2),
                center.Move(refDir * -1, width / 2).Move(secondRefDir * -1, length / 2),
                center.Move(refDir, width / 2).Move(secondRefDir * -1, length / 2),
                center.Move(refDir, width / 2).Move(secondRefDir, length / 2),
            };
            polyline.Commit();

            var extr = builder.SolidBuilder.PreCreateExtrusion();
            extr.Depth = height;
            extr.Direction = dir;
            extr.Profiles = new IXPlanarRegion[] { builder.CreatePlanarSheet(builder.CreateRegionFromSegments(polyline)).Bodies.First() };
            extr.Commit();

            return extr;
        }

        /// <summary>
        /// Creates solid cylindrical extrusion from input parameters
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="center">Center of the cylinder base</param>
        /// <param name="axis">Direction of the cylinder</param>
        /// <param name="radius">Radius of the cylinder</param>
        /// <param name="height">Height of the cylinder</param>
        /// <returns>Cylindrical solid extrusion</returns>
        public static IXExtrusion CreateSolidCylinder(this IXGeometryBuilder builder, Point center, Vector axis,
            double radius, double height) => CreateCylinder(builder, builder.SolidBuilder, center, axis, radius, height);

        /// <summary>
        /// Creates surface cylindrical extrusion from input parameters
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="center">Center of the cylinder base</param>
        /// <param name="axis">Direction of the cylinder</param>
        /// <param name="radius">Radius of the cylinder</param>
        /// <param name="height">Height of the cylinder</param>
        /// <returns>Cylindrical surface extrusion</returns>
        public static IXExtrusion CreateSurfaceCylinder(this IXGeometryBuilder builder, Point center, Vector axis,
            double radius, double height) => CreateCylinder(builder, builder.SheetBuilder, center, axis, radius, height);

        /// <summary>
        /// Create a conical revolve body
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="center">Center of the cone base</param>
        /// <param name="axis">Cone axis</param>
        /// <param name="baseDiam">Base diameter of the cone</param>
        /// <param name="topDiam">Top diameter of the cone</param>
        /// <param name="height">Height of the cone</param>
        /// <returns></returns>
        public static IXRevolve CreateSolidCone(this IXGeometryBuilder builder, Point center, Vector axis,
            double baseDiam, double topDiam, double height)
        {
            var refDir = axis.CreateAnyPerpendicular();

            var profile = builder.WireBuilder.PreCreatePolyline();
            profile.Points = new Point[]
            {
                center,
                center.Move(axis, height),
                center.Move(axis, height).Move(refDir, topDiam / 2),
                center.Move(refDir, baseDiam / 2),
                center
            };
            profile.Commit();

            var revLine = builder.WireBuilder.PreCreateLine();
            revLine.Geometry = new Line(center, center.Move(axis, 1));
            revLine.Commit();

            var rev = builder.SolidBuilder.PreCreateRevolve();
            rev.Axis = revLine;
            rev.Angle = Math.PI * 2;
            rev.Profiles = new IXPlanarRegion[] { builder.CreatePlanarSheet(builder.CreateRegionFromSegments(profile)).Bodies.First() };
            rev.Commit();

            return rev;
        }

        /// <summary>
        /// Creates solid body extrusion
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="depth">Extrusion depth</param>
        /// <param name="direction">Direction of the extrusion</param>
        /// <param name="profiles">Extrusion profiles</param>
        /// <returns>Extrusion primitive</returns>
        public static IXExtrusion CreateSolidExtrusion(this IXGeometryBuilder builder, 
            double depth, Vector direction, params IXPlanarRegion[] profiles) 
        {
            var extr = builder.SolidBuilder.PreCreateExtrusion();
            extr.Depth = depth;
            extr.Direction = direction;
            extr.Profiles = profiles;
            extr.Commit();

            return extr;
        }

        /// <summary>
        /// Creates solid body revolve
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="axis">Revolution axis</param>
        /// <param name="angle">Revolution angle</param>
        /// <param name="profiles">Profiles to revolve</param>
        /// <returns>Revolve primitive</returns>
        public static IXRevolve CreateSolidRevolve(this IXGeometryBuilder builder, IXLine axis, double angle, params IXPlanarRegion[] profiles)
        {
            var rev = builder.SolidBuilder.PreCreateRevolve();
            rev.Angle = angle;
            rev.Axis = axis;
            rev.Profiles = profiles;
            rev.Commit();

            return rev;
        }

        /// <summary>
        /// Creates solid body sweep
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="path">Sweep path</param>
        /// <param name="profiles">Profiles to sweep</param>
        /// <returns>Sweep primitive</returns>
        public static IXSweep CreateSolidSweep(this IXGeometryBuilder builder, IXSegment path, params IXPlanarRegion[] profiles)
        {
            var sweep = builder.SolidBuilder.PreCreateSweep();
            sweep.Profiles = profiles;
            sweep.Path = path;
            sweep.Commit();

            return sweep;
        }

        /// <summary>
        /// Creates the planar sheet body
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="boundary">Boundary</param>
        /// <returns>Planar sheet primitive</returns>
        public static IXPlanarSheet CreatePlanarSheet(this IXGeometryBuilder builder, IXPlanarRegion boundary)
        {
            var surf = builder.SheetBuilder.PreCreatePlanarSheet();
            surf.Region = boundary;
            surf.Commit();

            return surf;
        }

        /// <summary>
        /// Creates a line segment
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="startPt">Start point</param>
        /// <param name="endPt">End point</param>
        /// <returns>Line segment</returns>
        public static IXLine CreateLine(this IXGeometryBuilder builder, Point startPt, Point endPt)
        {
            var line = builder.WireBuilder.PreCreateLine();
            line.Geometry = new Line(startPt, endPt);
            line.Commit();

            return line;
        }

        /// <summary>
        /// Creates circle segment
        /// </summary>
        /// <param name="builder">Builder</param>
        /// <param name="centerPt">Center point</param>
        /// <param name="axis">Axis of the circle</param>
        /// <param name="diameter">Diameter of the circle</param>
        /// <returns>Circle segment</returns>
        public static IXCircle CreateCircle(this IXGeometryBuilder builder, Point centerPt, Vector axis, double diameter)
        {
            var circle = builder.WireBuilder.PreCreateCircle();
            circle.Geometry = new Circle(new Axis(centerPt, axis), diameter);
            circle.Commit();

            return circle;
        }

        /// <summary>
        /// Creates the point
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="coordinate">Location of the point</param>
        /// <returns>Point</returns>
        public static IXPoint CreatePoint(this IXGeometryBuilder builder, Point coordinate)
        {
            var point = builder.WireBuilder.PreCreatePoint();
            point.Coordinate = coordinate;
            point.Commit();
            return point;
        }

        /// <summary>
        /// Creates the segment of the line
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="startPt">Start point</param>
        /// <param name="endPt">End point</param>
        /// <returns>Line curve</returns>
        public static IXLineCurve CreateLineCurve(this IXGeometryBuilder builder, Point startPt, Point endPt)
        {
            var line = builder.WireBuilder.PreCreate<IXLineCurve>();
            line.Geometry = new Line(startPt, endPt);
            line.Commit();
            return line;
        }

        /// <summary>
        /// Creates the circle
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="centerPt">Center of the circle</param>
        /// <param name="axis">Axis of the circle</param>
        /// <param name="diam">Diameter</param>
        /// <returns>Circle curve</returns>
        public static IXCircleCurve CreateCircleCurve(this IXGeometryBuilder builder, Point centerPt, Vector axis, double diam)
        {
            var circle = builder.WireBuilder.PreCreate<IXCircleCurve>();
            circle.Geometry = new Circle(new Axis(centerPt, axis), diam);
            circle.Commit();
            return circle;
        }

        /// <summary>
        /// Creates the arc
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="centerPt">Center of the arc</param>
        /// <param name="axis">Axis of the arc, arc is directed counterclockwise around it</param>
        /// <param name="startPt">Start point</param>
        /// <param name="endPt">End point, same as the start point for the full circle</param>
        /// <returns>Arc curve</returns>
        public static IXArcCurve CreateArcCurve(this IXGeometryBuilder builder, Point centerPt, Vector axis, Point startPt, Point endPt)
        {
            var arc = builder.WireBuilder.PreCreate<IXArcCurve>();
            arc.Geometry = new Circle(new Axis(centerPt, axis), (centerPt - startPt).GetLength() * 2);
            arc.Start = startPt;
            arc.End = endPt;
            arc.Commit();
            return arc;
        }

        /// <summary>
        /// Creates the spline through the points
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="points">Points</param>
        /// <param name="startDir">Direction at the first point or null</param>
        /// <param name="endDir">Direction at the last point or null</param>
        /// <returns>Spline curve</returns>
        public static IXSplineCurve CreateSpline(this IXGeometryBuilder builder, Point[] points, Vector? startDir = null, Vector? endDir = null)
            => builder.CreateSpline(points.Select((p, i) => new SplineHandle(p, i == 0 ? startDir : (i == points.Length - 1 ? endDir : null))).ToArray());

        /// <summary>
        /// Creates the spline through the points with the optional directions
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="points">Points</param>
        /// <returns>Spline curve</returns>
        public static IXSplineCurve CreateSpline(this IXGeometryBuilder builder, SplineHandle[] points)
        {
            var spline = builder.WireBuilder.PreCreateSpline();
            spline.Points = points;
            spline.Commit();
            return spline;
        }

        /// <summary>
        /// Creates the sheet through the profile and guide curves
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="profiles">Profiles in the order they are connected by the loft</param>
        /// <param name="guides">Guides in the order they are crossed by the profiles or null if the loft is only defined by the profiles</param>
        /// <returns>Loft primitive</returns>
        public static IXLoft CreateSurfaceLoft(this IXGeometryBuilder builder, IXCurve[] profiles, IXCurve[] guides = null)
        {
            var loft = builder.SheetBuilder.PreCreateLoft();
            loft.Profiles = profiles;
            loft.Guides = guides;
            loft.Commit();
            return loft;
        }

        /// <summary>
        /// Creates the solid by adding the thickness to the sheet body
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="body">Sheet body to thicken, this body is not changed</param>
        /// <param name="direction">Side of the sheet body where the thickness is added</param>
        /// <param name="thickness">Thickness in meters</param>
        /// <returns>Thicken primitive</returns>
        public static IXThicken CreateThicken(this IXGeometryBuilder builder, IXSheetBody body, Vector direction, double thickness)
        {
            var thicken = builder.SolidBuilder.PreCreateThicken();
            thicken.Body = body;
            thicken.Direction = direction;
            thicken.Thickness = thickness;
            thicken.Commit();
            return thicken;
        }

        /// <summary>
        /// Creates the solid by rounding all edges of another solid
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="body">Body to round the edges of, this body is not changed</param>
        /// <param name="radius">Radius of the fillet in meters</param>
        /// <returns>Fillet primitive</returns>
        public static IXFillet CreateFillet(this IXGeometryBuilder builder, IXSolidBody body, double radius)
        {
            var fillet = builder.SolidBuilder.PreCreateFillet();
            fillet.Body = body;
            fillet.Radius = radius;
            fillet.Commit();
            return fillet;
        }

        /// <summary>
        /// Creates the solid body from the closed mesh
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="mesh">Closed mesh in meters</param>
        /// <returns>Mesh primitive</returns>
        public static IXMeshPrimitive CreateSolidMesh(this IXGeometryBuilder builder, TriangleMesh mesh) => CreateMesh(builder.SolidBuilder, mesh);

        /// <summary>
        /// Creates the sheet body from the mesh
        /// </summary>
        /// <param name="builder">Geometry builder</param>
        /// <param name="mesh">Mesh in meters</param>
        /// <returns>Mesh primitive</returns>
        public static IXMeshPrimitive CreateSheetMesh(this IXGeometryBuilder builder, TriangleMesh mesh) => CreateMesh(builder.SheetBuilder, mesh);

        private static IXMeshPrimitive CreateMesh(IX3DGeometryBuilder geomBuilder, TriangleMesh mesh)
        {
            var primitive = geomBuilder.PreCreateMesh();
            primitive.Mesh = mesh;
            primitive.Commit();
            return primitive;
        }

        private static IXExtrusion CreateCylinder(IXGeometryBuilder builder,
            IX3DGeometryBuilder geomBuilder, Point center, Vector axis,
            double radius, double height)
        {
            var arc = builder.WireBuilder.PreCreateCircle();
            arc.Geometry = new Circle(new Axis(center, axis), radius * 2);
            arc.Commit();

            var extr = geomBuilder.PreCreateExtrusion();
            extr.Depth = height;
            extr.Direction = axis;
            extr.Profiles = new IXPlanarRegion[] { builder.CreatePlanarSheet(builder.CreateRegionFromSegments(arc)).Bodies.First() };
            extr.Commit();

            return extr;
        }
    }
}
