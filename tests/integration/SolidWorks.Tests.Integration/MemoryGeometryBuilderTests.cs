using NUnit.Framework;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xarial.XCad.Base;
using Xarial.XCad.Documents;
using Xarial.XCad.Features;
using Xarial.XCad.Geometry;
using Xarial.XCad.Geometry.Curves;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Geometry.Wires;
using Xarial.XCad.SolidWorks.Documents;
using Xarial.XCad.SolidWorks.Features;
using Xarial.XCad.SolidWorks.Geometry;
using Xarial.XCad.SolidWorks.Geometry.Curves;

namespace SolidWorks.Tests.Integration
{
    public class MemoryGeometryBuilderTests : IntegrationTests
    {
        [Test]
        public void CircleSweepTest()
        {
            int faceCount;
            double[] massPrps;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var sweepCircle = Application.MemoryGeometryBuilder.WireBuilder.PreCreateCircle();
                sweepCircle.Geometry = new Circle(new Axis(new Point(0, 0, 0), new Vector(0, 0, 1)), 0.01);
                sweepCircle.Commit();

                var sweepLine = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
                sweepLine.Geometry = new Line(new Point(0, 0, 0), new Point(1, 1, 1));
                sweepLine.Commit();

                var sweep = Application.MemoryGeometryBuilder.SolidBuilder.PreCreateSweep();
                sweep.Profiles = new IXPlanarRegion[] { Application.MemoryGeometryBuilder.CreatePlanarSheet(
                    Application.MemoryGeometryBuilder.CreateRegionFromSegments(sweepCircle)).Bodies.First() };
                sweep.Path = sweepLine;
                sweep.Commit();

                var body = (sweep.Bodies.First() as ISwBody).Body;

                var feat = (doc.Document as ISwPart).Part.CreateFeatureFromBody3(body, false, 0) as IFeature;

                faceCount = feat.GetFaceCount();
                massPrps = feat.IGetBody2().GetMassProperties(0) as double[];
            }

            Assert.AreEqual(3, faceCount);
            Assert.That(0.49999999396850558, Is.EqualTo(massPrps[0]).Within(0.001).Percent);
            Assert.That(0.50000000621319451, Is.EqualTo(massPrps[1]).Within(0.001).Percent);
            Assert.That(0.4999999999985747, Is.EqualTo(massPrps[2]).Within(0.001).Percent);
            Assert.That(7.8539510270934476E-05, Is.EqualTo(massPrps[3]).Within(0.001).Percent);
            Assert.That(0.043845670222023812, Is.EqualTo(massPrps[4]).Within(0.001).Percent);
        }

        [Test]
        public void ConeTest()
        {
            int faceCount;
            double[] massPrps;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var cone = Application.MemoryGeometryBuilder.CreateSolidCone(
                    new Point(0, 0, 0),
                    new Vector(1, 1, 1),
                    0.1, 0.05, 0.2);

                var body = (cone.Bodies.First() as ISwBody).Body;

                var feat = (doc.Document as ISwPart).Part.CreateFeatureFromBody3(body, false, 0) as IFeature;

                faceCount = feat.GetFaceCount();
                massPrps = feat.IGetBody2().GetMassProperties(0) as double[];
            }

            Assert.AreEqual(3, faceCount);
            Assert.That(0.045363235436327753, Is.EqualTo(massPrps[0]).Within(0.001).Percent);
            Assert.That(0.045363235436327753, Is.EqualTo(massPrps[1]).Within(0.001).Percent);
            Assert.That(0.045363235436327753, Is.EqualTo(massPrps[2]).Within(0.001).Percent);
            Assert.That(0.00091629785729702325, Is.EqualTo(massPrps[3]).Within(0.001).Percent);
            Assert.That(0.057308095255097079, Is.EqualTo(massPrps[4]).Within(0.001).Percent);
        }

        [Test]
        public void CircleRevolveTest()
        {
            int faceCount;
            double[] massPrps;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var circle = Application.MemoryGeometryBuilder.WireBuilder.PreCreateCircle();
                circle.Geometry = new Circle(new Axis(new Point(-0.1, 0, 0), new Vector(0, 0, 1)), 0.01);
                circle.Commit();

                var axis = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
                axis.Geometry = new Line(new Point(0, 0, 0), new Point(0, 1, 0));
                axis.Commit();

                var rev = Application.MemoryGeometryBuilder.SolidBuilder.PreCreateRevolve();
                rev.Angle = Math.PI * 2;
                rev.Axis = axis;
                rev.Profiles = new IXPlanarRegion[] { Application.MemoryGeometryBuilder.CreatePlanarSheet(
                    Application.MemoryGeometryBuilder.CreateRegionFromSegments(circle)).Bodies.First() };
                rev.Commit();

                var body = (rev.Bodies.First() as ISwBody).Body;

                var feat = (doc.Document as ISwPart).Part.CreateFeatureFromBody3(body, false, 0) as IFeature;

                faceCount = feat.GetFaceCount();
                massPrps = feat.IGetBody2().GetMassProperties(0) as double[];
            }

            Assert.AreEqual(1, faceCount);
            Assert.That(3.9006081899147006E-18, Is.EqualTo(massPrps[0]).Within(0.001).Percent);
            Assert.That(0, Is.EqualTo(massPrps[1]).Within(0.001).Percent);
            Assert.That(0, Is.EqualTo(massPrps[2]).Within(0.001).Percent);
            Assert.That(4.9348022005446818E-05, Is.EqualTo(massPrps[3]).Within(0.001).Percent);
            Assert.That(0.019739208802178717, Is.EqualTo(massPrps[4]).Within(0.001).Percent);
        }

        [Test]
        public void BoxTest()
        {
            int faceCount;
            double[] massPrps;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var box = Application.MemoryGeometryBuilder.CreateSolidBox(
                    new Point(0, 0, 0),
                    new Vector(1, 1, 1),
                    new Vector(1, 1, 1).CreateAnyPerpendicular(),
                    0.1, 0.2, 0.3);

                var body = (box.Bodies.First() as ISwBody).Body;

                var feat = (doc.Document as ISwPart).Part.CreateFeatureFromBody3(body, false, 0) as IFeature;

                faceCount = feat.GetFaceCount();
                massPrps = feat.IGetBody2().GetMassProperties(0) as double[];
            }

            Assert.AreEqual(6, faceCount);
            Assert.That(0.086602540378443879, Is.EqualTo(massPrps[0]).Within(0.001).Percent);
            Assert.That(0.086602540378443879, Is.EqualTo(massPrps[1]).Within(0.001).Percent);
            Assert.That(0.086602540378443879, Is.EqualTo(massPrps[2]).Within(0.001).Percent);
            Assert.That(0.0060000000000000036, Is.EqualTo(massPrps[3]).Within(0.001).Percent);
            Assert.That(0.22000000000000014, Is.EqualTo(massPrps[4]).Within(0.001).Percent);
        }

        [Test]
        public void ExtrusionTest()
        {
            int faceCount;
            double[] massPrps;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var polyline = Application.MemoryGeometryBuilder.WireBuilder.PreCreatePolyline();
                polyline.Points = new Point[]
                {
                    new Point(0, 0, 0),
                    new Point(0.1, 0.1, 0),
                    new Point(0.2, 0, 0),
                    new Point(0, 0, 0)
                };
                polyline.Commit();

                var extr = Application.MemoryGeometryBuilder.SolidBuilder.PreCreateExtrusion();
                extr.Depth = 0.5;
                extr.Direction = new Vector(1, 1, 1);
                extr.Profiles = new IXPlanarRegion[] { Application.MemoryGeometryBuilder.CreatePlanarSheet(
                    Application.MemoryGeometryBuilder.CreateRegionFromSegments(polyline)).Bodies.First() };
                extr.Commit();

                var body = (extr.Bodies.First() as ISwBody).Body;

                var feat = (doc.Document as ISwPart).Part.CreateFeatureFromBody3(body, false, 0) as IFeature;

                faceCount = feat.GetFaceCount();
                massPrps = feat.IGetBody2().GetMassProperties(0) as double[];
            }

            Assert.AreEqual(5, faceCount);
            Assert.That(0.24433756729740647, Is.EqualTo(massPrps[0]).Within(0.001).Percent);
            Assert.That(0.17767090063073979, Is.EqualTo(massPrps[1]).Within(0.001).Percent);
            Assert.That(0.14433756729740646, Is.EqualTo(massPrps[2]).Within(0.001).Percent);
            Assert.That(0.002886751345948132, Is.EqualTo(massPrps[3]).Within(0.001).Percent);
            Assert.That(0.21318516525781389, Is.EqualTo(massPrps[4]).Within(0.001).Percent);
        }

        [Test]
        public void RegionPlaneTest()
        {
            var plane1 = Application.MemoryGeometryBuilder.CreateRegionFromSegments(
                Application.MemoryGeometryBuilder.CreateLine(new Point(0, 0, 0), new Point(1, 0, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(1, 0, 0), new Point(1, 1, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(1, 1, 0), new Point(0, 1, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(0, 1, 0), new Point(0, 0, 0))
                ).Plane;

            var plane2 = Application.MemoryGeometryBuilder.CreateRegionFromSegments(
                Application.MemoryGeometryBuilder.CreateLine(new Point(0, 0, 0), new Point(0.5, 0, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(0.5, 0, 0), new Point(1, 0, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(1, 0, 0), new Point(1, 1, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(1, 1, 0), new Point(0, 1, 0)),
                Application.MemoryGeometryBuilder.CreateLine(new Point(0, 1, 0), new Point(0, 0, 0))
                ).Plane;

            var poly1 = Application.MemoryGeometryBuilder.WireBuilder.PreCreatePolyline();
            poly1.Points = new Point[] { new Point(0, 0, 0), new Point(1, 0, 0), new Point(1, 1, 0) };
            poly1.Mode = PolylineMode_e.Loop;
            poly1.Commit();

            var plane3 = Application.MemoryGeometryBuilder.CreateRegionFromSegments(poly1).Plane;

            var poly2 = Application.MemoryGeometryBuilder.WireBuilder.PreCreatePolyline();
            poly2.Points = new Point[] { new Point(0, 0, 0), new Point(0.5, 0, 0), new Point(1, 0, 0), new Point(1, 1, 0) };
            poly2.Mode = PolylineMode_e.Loop;
            poly2.Commit();

            var plane4 = Application.MemoryGeometryBuilder.CreateRegionFromSegments(poly2).Plane;

            var circleCurve = (ISwCurve)Application.MemoryGeometryBuilder.CreateCircle(new Point(0, 0, 0), new Vector(0, 0, 1), 0.1);
            var bSplineCurve = circleCurve.Curves.First().ICopy().MakeBsplineCurve2();

            var plane5 = Application.MemoryGeometryBuilder.CreateRegionFromSegments(
                Application.CreateObjectFromDispatch<ISwCurve>(bSplineCurve, null)).Plane;

            var poly3 = Application.MemoryGeometryBuilder.WireBuilder.PreCreatePolyline();
            poly3.Points = new Point[] { new Point(0, 0, 0), new Point(0.5, 0, 0), new Point(1, 0, 0) };
            poly3.Mode = PolylineMode_e.Loop;
            poly3.Commit();

            Assert.Throws<Exception>(() => 
            {
                var p = Application.MemoryGeometryBuilder.CreateRegionFromSegments(poly3).Plane; 
            });

            Assert.Throws<Exception>(() =>
            {
                var p = Application.MemoryGeometryBuilder.CreateRegionFromSegments(
                    Application.MemoryGeometryBuilder.CreateLine(new Point(0, 0, 0), new Point(0.5, 0, 0)),
                    Application.MemoryGeometryBuilder.CreateLine(new Point(0.5, 0, 0), new Point(1, 0, 0)),
                    Application.MemoryGeometryBuilder.CreateLine(new Point(1, 0, 0), new Point(0, 0, 0))).Plane;
            });

            var norm1 = plane1.Normal.Normalize();
            var norm2 = plane2.Normal.Normalize();
            var norm3 = plane3.Normal.Normalize();
            var norm4 = plane4.Normal.Normalize();
            var norm5 = plane5.Normal.Normalize();

            Assert.That(norm1.X, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm1.Y, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm1.Z, Is.EqualTo(1).Within(0.0001).Percent);

            Assert.That(norm2.X, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm2.Y, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm2.Z, Is.EqualTo(1).Within(0.0001).Percent);

            Assert.That(norm3.X, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm3.Y, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm3.Z, Is.EqualTo(1).Within(0.0001).Percent);

            Assert.That(norm4.X, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm4.Y, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm4.Z, Is.EqualTo(1).Within(0.0001).Percent);

            Assert.That(norm5.X, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm5.Y, Is.EqualTo(0).Within(0.0001).Percent);
            Assert.That(norm5.Z, Is.EqualTo(1).Within(0.0001).Percent);
        }

        [Test]
        public void ExtrusionPolylineTest()
        {
            var profile = Application.MemoryGeometryBuilder.WireBuilder.PreCreatePolyline();

            profile.Points = new Point[]
            {
                new Point(0, 0, 0),
                new Point(0.1, 0, 0),
                new Point(0.1, 0.1, 0),
                new Point(0, 0.1, 0),
                new Point(0, 0, 0),
            };

            profile.Commit();

            var profileReg = Application.MemoryGeometryBuilder.CreateRegionFromSegments(profile);

            var ext = Application.MemoryGeometryBuilder.CreateSolidExtrusion(0.1, new Vector(0, 0, 1), profileReg);

            var body = (IXSolidBody)ext.Bodies.First();

            var vol = body.Volume;
            Assert.That(0.001, Is.EqualTo(vol).Within(0.001).Percent);
        }

        [Test]
        public void CylinderTest()
        {
            int faceCount;
            double[] massPrps;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var cyl = Application.MemoryGeometryBuilder.CreateSolidCylinder(
                new Point(0, 0, 0), new Vector(1, 0, 0), 0.1, 0.2);

                var body = (cyl.Bodies.First() as ISwBody).Body;

                var feat = (doc.Document as ISwPart).Part.CreateFeatureFromBody3(body, false, 0) as IFeature;

                faceCount = feat.GetFaceCount();
                massPrps = feat.IGetBody2().GetMassProperties(0) as double[];
            }

            Assert.AreEqual(3, faceCount);
            Assert.That(0.10000000000000002, Is.EqualTo(massPrps[0]).Within(0.001).Percent);
            Assert.That(1.949085916259688E-18, Is.EqualTo(massPrps[1]).Within(0.001).Percent);
            Assert.That(0, Is.EqualTo(massPrps[2]).Within(0.001).Percent);
            Assert.That(0.0062831853071795875, Is.EqualTo(massPrps[3]).Within(0.001).Percent);
            Assert.That(0.18849555921538758, Is.EqualTo(massPrps[4]).Within(0.001).Percent);
        }

        [Test]
        public void PlanarSheetTest()
        {
            bool isPlanar;
            bool isCircular;
            int edgeCount;
            double[] normal;
            double[] circleParams;

            using (var doc = NewDataDocument(swDocumentTypes_e.swDocPART))
            {
                var arc = Application.MemoryGeometryBuilder.WireBuilder.PreCreateCircle();
                arc.Geometry = new Circle(new Axis(new Point(0.75, 0.5, 0.15), new Vector(1E-16d, 0, 1)), 2.5);
                arc.Commit();
                var face = Application.MemoryGeometryBuilder.CreatePlanarSheet(
                    Application.MemoryGeometryBuilder.CreateRegionFromSegments(arc)).Bodies.First().Faces.First();
                isPlanar = face is IXPlanarFace;
                edgeCount = (face as ISwFace).Face.GetEdgeCount();
                isCircular = (((face as ISwFace).Face.GetEdges() as object[]).First() as IEdge).IGetCurve().IsCircle();
                circleParams = (double[])(((face as ISwFace).Face.GetEdges() as object[]).First() as IEdge).IGetCurve().CircleParams;
                normal = (face as ISwFace).Face.Normal as double[];
            }

            Assert.AreEqual(true, isPlanar);
            Assert.AreEqual(true, isCircular);
            Assert.AreEqual(1, edgeCount);
            AssertCompareDoubles(0, normal[0]);
            AssertCompareDoubles(0, normal[1]);
            AssertCompareDoubles(1, normal[2]);
            Assert.That(0.75, Is.EqualTo(circleParams[0]).Within(0.001).Percent);
            Assert.That(0.5, Is.EqualTo(circleParams[1]).Within(0.001).Percent);
            Assert.That(0.15, Is.EqualTo(circleParams[2]).Within(0.001).Percent);
            Assert.That(1.25, Is.EqualTo(circleParams[6]).Within(0.001).Percent);
        }

        [Test]
        public void PlanarSheetInnerLoops()
        {
            var polyline = Application.MemoryGeometryBuilder.WireBuilder.PreCreatePolyline();
            polyline.Mode = PolylineMode_e.Loop;
            polyline.Points = new Point[]
            {
                new Point(-0.1, 0.1, 0),
                new Point(0.1, 0.1, 0),
                new Point(0.1, -0.1, 0),
                new Point(-0.1, -0.1, 0)
            };
            polyline.Commit();

            var outerLoop = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLoop();
            outerLoop.Segments = new IXSegment[] { polyline };
            outerLoop.Commit();

            var innerSeg1 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateCircle();
            innerSeg1.Geometry = new Circle(new Axis(new Point(0, 0, 0), new Vector(0, 0, 1)), 0.01);
            innerSeg1.Commit();

            var innerLoop1 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLoop();
            innerLoop1.Segments = new IXSegment[]
            {
                innerSeg1
            };

            innerLoop1.Commit();

            var innerSeg2 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
            innerSeg2.Geometry = new Line(new Point(0.05, 0.05, 0), new Point(0.05, 0.07, 0));
            innerSeg2.Commit();

            var innerSeg3 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
            innerSeg3.Geometry = new Line(new Point(0.05, 0.07, 0), new Point(0.07, 0.07, 0));
            innerSeg3.Commit();

            var innerSeg4 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
            innerSeg4.Geometry = new Line(new Point(0.07, 0.07, 0), new Point(0.05, 0.05, 0));
            innerSeg4.Commit();

            var innerLoop2 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateLoop();
            innerLoop2.Segments = new IXSegment[]
            {
                innerSeg2,
                innerSeg3,
                innerSeg4
            };
            innerLoop2.Commit();

            var reg = Application.MemoryGeometryBuilder.PreCreatePlanarRegion();
            reg.OuterLoop = outerLoop;
            reg.InnerLoops = new IXLoop[] { innerLoop1, innerLoop2 };
            reg.Commit();

            var planarBody = ((ISwPlanarRegion)reg).PlanarSheetBody.Body;

            var face = planarBody.IGetFirstFace();

            Assert.AreEqual((int)swBodyType_e.swSheetBody, planarBody.GetType());
            Assert.AreEqual(1, planarBody.GetFaceCount());
            Assert.That(0.039721460183660261, Is.EqualTo(face.GetArea()).Within(0.001).Percent);
            Assert.AreEqual(8, face.GetEdgeCount());
            Assert.AreEqual(3, face.GetLoopCount());
        }

        [Test]
        public void PlanarSheetSketchRegionTest()
        {
            double area1;
            double area2;

            using (var doc = OpenDataDocument("SketchRegion1.SLDPRT"))
            {
                var part = (IXPart)doc.Document;

                var sketch1 = (IXSketch2D)part.Features["Sketch1"];

                var reg1 = sketch1.Regions.First();

                var surf1 = Application.MemoryGeometryBuilder.CreatePlanarSheet(reg1);

                area1 = surf1.Bodies.First().Faces.First().Area;

                var sketch2 = (IXSketch2D)part.Features["Sketch2"];

                var reg2 = sketch2.Regions.First();

                var surf2 = Application.MemoryGeometryBuilder.CreatePlanarSheet(reg2);

                area2 = surf2.Bodies.First().Faces.First().Area;
            }

            Assert.That(0.00105942, Is.EqualTo(area1).Within(0.001).Percent);
            Assert.That(0.0017281361716421462, Is.EqualTo(area2).Within(0.001).Percent);
        }

        [Test]
        public void RegionLoopsTest()
        {
            Type[] faceOuterLoop;
            Type[][] faceInnerLoops;
            Type[] skRegOuterLoop;
            Type[][] skRegInnerLoops;

            using (var doc = OpenDataDocument("Regions.SLDPRT"))
            {
                var part = (ISwPart)doc.Document;
                var face = part.Bodies.First().Faces.First(f => ((ISwFace)f).Face.GetEdgeCount() == 8);

                var skReg = ((ISwSketch2D)part.Features["Sketch1"]).Regions.First(r => r.Region.GetEdgesCount() == 8);

                faceOuterLoop = face.OuterLoop.Segments.Select(x => x.GetType()).ToArray();
                faceInnerLoops = face.InnerLoops.Select(l => l.Segments.Select(x => x.GetType()).ToArray()).ToArray();

                skRegOuterLoop = skReg.OuterLoop.Segments.Select(x => x.GetType()).ToArray();
                skRegInnerLoops = skReg.InnerLoops.Select(l => l.Segments.Select(x => x.GetType()).ToArray()).ToArray();
            }

            Assert.AreEqual(4, faceOuterLoop.Length);
            Assert.That(faceOuterLoop.All(x => typeof(ISwLinearEdge).IsAssignableFrom(x)));
            Assert.AreEqual(2, faceInnerLoops.Length);
            Assert.That(faceInnerLoops.Any(l => l.Length == 1) && faceInnerLoops.First(l => l.Length == 1).All(x => typeof(ISwCircularEdge).IsAssignableFrom(x)));
            Assert.That(faceInnerLoops.Any(l => l.Length == 3) && faceInnerLoops.First(l => l.Length == 3).All(x => typeof(ISwLinearEdge).IsAssignableFrom(x)));

            Assert.AreEqual(4, skRegOuterLoop.Length);
            Assert.That(skRegOuterLoop.All(x => typeof(ISwLinearEdge).IsAssignableFrom(x)));
            Assert.AreEqual(2, skRegInnerLoops.Length);
            Assert.That(skRegInnerLoops.Any(l => l.Length == 1) && faceInnerLoops.First(l => l.Length == 1).All(x => typeof(ISwCircularEdge).IsAssignableFrom(x)));
            Assert.That(skRegInnerLoops.Any(l => l.Length == 3) && faceInnerLoops.First(l => l.Length == 3).All(x => typeof(ISwLinearEdge).IsAssignableFrom(x)));
        }

        [Test]
        public void SurfaceKnitTest()
        {
            int b1Count;
            int f1Count;
            double a1;

            int b2Count;
            int f2_1Count;
            int f2_2Count;
            double a2_1;
            double a2_2;

            using (var doc = OpenDataDocument("FacePart.SLDPRT"))
            {
                var part = (ISwPart)doc.Document;

                var face1 = part.CreateObjectFromDispatch<ISwFace>(part.Part.GetEntityByName("FACE1", (int)swSelectType_e.swSelFACES));//0.00743892
                var face2 = part.CreateObjectFromDispatch<ISwFace>(part.Part.GetEntityByName("FACE2", (int)swSelectType_e.swSelFACES));//0.01130973
                var face3 = part.CreateObjectFromDispatch<ISwFace>(part.Part.GetEntityByName("FACE3", (int)swSelectType_e.swSelFACES));//0.01202536
                var face4 = part.CreateObjectFromDispatch<ISwFace>(part.Part.GetEntityByName("FACE4", (int)swSelectType_e.swSelFACES));//0.01463892

                var knit1 = Application.MemoryGeometryBuilder.SheetBuilder.PreCreateKnit();
                knit1.Regions = new IXRegion[] { face2, face3 };
                knit1.Commit();

                b1Count = knit1.Bodies.Length;
                f1Count = knit1.Bodies[0].Faces.Count();
                a1 = knit1.Bodies[0].Faces.Sum(f => f.Area);

                var knit2 = Application.MemoryGeometryBuilder.SheetBuilder.PreCreateKnit();
                knit2.Regions = new IXRegion[] { face1, face3, face4 };
                knit2.Commit();

                b2Count = knit2.Bodies.Length;
                f2_1Count = knit2.Bodies[0].Faces.Count();
                f2_2Count = knit2.Bodies[1].Faces.Count();
                a2_1 = knit2.Bodies[0].Faces.Sum(f => f.Area);
                a2_2 = knit2.Bodies[1].Faces.Sum(f => f.Area);
            }

            Assert.AreEqual(1, b1Count);
            Assert.AreEqual(2, f1Count);
            Assert.That(0.01130973 + 0.01202536, Is.EqualTo(a1).Within(0.01).Percent);

            Assert.AreEqual(2, b2Count);
            Assert.AreEqual(2, f2_1Count);
            Assert.AreEqual(1, f2_2Count);
            Assert.That(0.00743892, Is.EqualTo(a2_2).Within(0.01).Percent);
            Assert.That(0.01202536 + 0.01463892, Is.EqualTo(a2_1).Within(0.01).Percent);
        }

        [Test]
        public void SerializeDeserializeTest()
        {
            double mass;

            using (var doc = OpenDataDocument("Features1.SLDPRT"))
            {
                var part = (ISwPart)doc.Document;

                byte[] buffer;

                using (var memStr = new MemoryStream())
                {
                    var body = part.Bodies.First();
                    Application.MemoryGeometryBuilder.SerializeBody(body, memStr);
                    buffer = memStr.ToArray();
                }

                using (var memStr = new MemoryStream(buffer))
                {
                    var body = (ISwBody)Application.MemoryGeometryBuilder.DeserializeBody(memStr);
                    mass = (body.Body.GetMassProperties(0) as double[])[3];
                }

                Assert.That(2.3851693679806192E-05, Is.EqualTo(mass).Within(0.001).Percent);
            }
        }

        [Test]
        public void ArcTest()
        {
            Type curve1Type;
            double curve1Length;
            double curve2Length;

            using (var doc = OpenDataDocument("FacePart.sldprt"))
            {
                var part = (ISwPart)doc.Document;
                var edge = part.CreateObjectFromDispatch<ISwEdge>(part.Part.GetEntityByName("EDGE1", (int)swSelectType_e.swSelEDGES));
                var curve1 = edge.Definition;
                curve1Type = curve1.GetType();
                curve1Length = curve1.Length;

                var arc2 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateArc();
                arc2.Geometry = new Circle(new Axis(new Point(0, 0, 0), new Vector(0, 0, -1)), 0.01);
                arc2.Start = new Point(-0.005, 0, 0);
                arc2.End = new Point(0, 0.005, 0);
                arc2.Commit();

                curve2Length = arc2.Length;
            }

            Assert.That(typeof(ISwArcCurve).IsAssignableFrom(curve1Type));
            Assert.That(0.09424777961, Is.EqualTo(curve1Length).Within(0.001).Percent);
            Assert.That(Math.PI * 0.01 * 0.25, Is.EqualTo(curve2Length).Within(0.001).Percent);
        }

        [Test]
        public void CircleTest()
        {
            Type curve1Type;
            double curve1Length;
            double curve2Length;

            using (var doc = OpenDataDocument("FacePart.sldprt"))
            {
                var part = (ISwPart)doc.Document;
                var edge = part.CreateObjectFromDispatch<ISwEdge>(part.Part.GetEntityByName("EDGE2", (int)swSelectType_e.swSelEDGES));
                var curve1 = edge.Definition;
                curve1Type = curve1.GetType();
                curve1Length = curve1.Length;

                var circle2 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateCircle();
                circle2.Geometry = new Circle(new Axis(new Point(0, 0, 0), new Vector(0, 0, -1)), 0.01);
                circle2.Commit();

                curve2Length = circle2.Length;
            }

            Assert.That(typeof(ISwCircleCurve).IsAssignableFrom(curve1Type) && !typeof(ISwArcCurve).IsAssignableFrom(curve1Type));
            Assert.That(0.12214774689, Is.EqualTo(curve1Length).Within(0.001).Percent);
            Assert.That(Math.PI * 0.01, Is.EqualTo(curve2Length).Within(0.001).Percent);
        }

        [Test]
        public void CreateWireBodyTest()
        {
            var line1 = (ISwLineCurve)Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
            line1.Geometry = new Line(new Point(10, 10, 10), new Point(20, 20, 20));
            
            var line2 = (ISwLineCurve)Application.MemoryGeometryBuilder.WireBuilder.PreCreateLine();
            line2.Geometry = new Line(new Point(20, 20, 20), new Point(30, 40, 50));
            line2.Commit();

            var body1 = line1.CreateBody();

            var body2 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateWireBody();
            body2.Segments = new IXSegment[] { line1, line2 };
            body2.Commit();

            var curve = body1.Segments.First();

            var firstEdge = (IEdge)((object[])((ISwBody)body1).Body.GetEdges()).First();

            var firstVert = (double[])firstEdge.IGetStartVertex().GetPoint();
            var secondVert = (double[])firstEdge.IGetEndVertex().GetPoint();

            Assert.IsInstanceOf<ISwLinearEdge>(curve);
            Assert.AreEqual((int)swBodyType_e.swWireBody, ((ISwBody)body1).Body.GetType());
            Assert.AreEqual(1, ((ISwBody)body1).Body.GetEdgeCount());
            Assert.AreEqual(2, ((ISwBody)body2).Body.GetEdgeCount());
            Assert.That(10, Is.EqualTo(firstVert[0]).Within(0.001).Percent);
            Assert.That(10, Is.EqualTo(firstVert[1]).Within(0.001).Percent);
            Assert.That(10, Is.EqualTo(firstVert[2]).Within(0.001).Percent);
            Assert.That(20, Is.EqualTo(secondVert[0]).Within(0.001).Percent);
            Assert.That(20, Is.EqualTo(secondVert[1]).Within(0.001).Percent);
            Assert.That(20, Is.EqualTo(secondVert[2]).Within(0.001).Percent);
        }

        [Test]
        public void CreateSurfaceLoftTest()
        {
            int faceCount1;
            double faceArea1;
            
            int faceCount2;
            double faceArea2;

            var line1 = Application.MemoryGeometryBuilder.CreateLineCurve(new Point(-0.1, 0.01, 0.1), new Point(0.1, 0, 0.2));
            var arc1 = Application.MemoryGeometryBuilder.WireBuilder.PreCreateArc();
            arc1.Start = new Point(-0.1, 0, 0);
            arc1.End = new Point(0, 0.1, 0);
            arc1.Geometry = new Circle(new Axis(new Point(0, 0, 0), new Vector(0, 0, -1)), 0.2);
            arc1.Commit();

            var loft1 = Application.MemoryGeometryBuilder.SheetBuilder.PreCreateLoft();
            loft1.Profiles = new IXCurve[] { line1, (IXCurve)arc1 };
            loft1.Commit();

            var body1 = ((ISwBody)loft1.Bodies.First()).Body;
            faceCount1 = body1.GetFaceCount();
            faceArea1 = body1.IGetFirstFace().GetArea();

            var circle2_1 = Application.MemoryGeometryBuilder.CreateCircleCurve(new Point(0, 0, 0), new Vector(0, 1, 0), 0.1);
            var circle2_2 = Application.MemoryGeometryBuilder.CreateCircleCurve(new Point(0.1, 0.2, 0), new Vector(0, 1, 0), 0.05);

            var loft2 = Application.MemoryGeometryBuilder.SheetBuilder.PreCreateLoft();
            loft2.Profiles = new IXCurve[] { circle2_1, circle2_2 };
            loft2.Commit();
            var body2 = ((ISwBody)loft2.Bodies.First()).Body;
            faceCount2 = body2.GetFaceCount();
            faceArea2 = body2.IGetFirstFace().GetArea();

            Assert.AreEqual(1, faceCount1);
            Assert.That(faceArea1, Is.EqualTo(0.026002760841539675).Within(0.001).Percent);

            Assert.AreEqual(1, faceCount2);
            Assert.That(faceArea2, Is.EqualTo(0.050252475535647226).Within(0.001).Percent);
        }

        [Test]
        public void CreateSurfaceLoftGuidesTest()
        {
            var builder = Application.MemoryGeometryBuilder;

            IXCurve CreateProfile(double x) => builder.CreateLineCurve(new Point(x, 0, 0), new Point(x, 0.1, 0));

            IXCurve CreateGuide(double y) => builder.CreateArcCurve(new Point(0.05, y, -0.12), new Vector(0, 1, 0), new Point(0, y, 0), new Point(0.1, y, 0));

            var guide1 = CreateGuide(0);
            var guide2 = CreateGuide(0.1);

            var profiles = new IXCurve[] { CreateProfile(0), CreateProfile(0.1) };

            var flatFace = ((ISwBody)builder.CreateSurfaceLoft(profiles).Bodies.Single()).Body.IGetFirstFace();
            var loft = builder.CreateSurfaceLoft(profiles, new IXCurve[] { guide1, guide2 });
            var face = ((ISwBody)loft.Bodies.Single()).Body.IGetFirstFace();

            double GetDistance(IFace2 targetFace, Point pt)
                => Vector.FromPoints(pt, new Point(((double[])targetFace.GetClosestPointOn(pt.X, pt.Y, pt.Z)).Take(3).ToArray())).GetLength();

            var apex1 = new Point(0.05, 0, 0.01);
            var apex2 = new Point(0.05, 0.1, 0.01);

            Assert.That(GetDistance(flatFace, apex1), Is.EqualTo(0.01).Within(1E-5));
            Assert.That(GetDistance(face, apex1), Is.EqualTo(0).Within(1E-5));
            Assert.That(GetDistance(face, apex2), Is.EqualTo(0).Within(1E-5));
        }
    }
}
