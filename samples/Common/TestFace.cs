using System;
using System.Collections.Generic;
using System.Drawing;
using Xarial.XCad;
using Xarial.XCad.Documents;
using Xarial.XCad.Enums;
using Xarial.XCad.Features;
using Xarial.XCad.Geometry;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Geometry.Surfaces;
using Xarial.XCad.Geometry.Wires;
using Point = Xarial.XCad.Geometry.Structures.Point;

namespace Samples.Common
{
    public class TestFace : TestSelObject, IXFace
    {
        public override IReadOnlyList<IXSelObject> RelatedObjects => new IXSelObject[] { Body };

        public IXBody Body { get; }

        public double Area { get; }

        public Color? Color { get; set; }

        public IXComponent Component => null;

        public bool Sense => false;

        public FaceShellType_e ShellType => FaceShellType_e.External;

        public IXEntityRepository AdjacentEntities => throw new NotSupportedException();

        public Box3D Box => throw new NotSupportedException();

        public IXSurface Definition => throw new NotSupportedException();

        public IXFeature Feature => throw new NotSupportedException();

        public IXLoop OuterLoop { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public IXLoop[] InnerLoops { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public TestFace(TestBody body, string name, double area) : base(body.Document, name)
        {
            Body = body;
            Area = area;
        }

        public Point FindClosestPoint(Point point) => throw new NotSupportedException();

        public bool TryProjectPoint(Point point, Vector direction, out Point projectedPoint) => throw new NotSupportedException();

        public void GetUVBoundary(out double uMin, out double uMax, out double vMin, out double vMax) => throw new NotSupportedException();

        public void CalculateUVParameter(Point point, out double uParam, out double vParam) => throw new NotSupportedException();
    }
}
