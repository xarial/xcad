using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Xarial.XCad;
using Xarial.XCad.Documents;
using Xarial.XCad.Geometry;
using Xarial.XCad.Geometry.Curves;
using Xarial.XCad.Geometry.Structures;

namespace Samples.Common
{
    public class TestBody : TestSelObject, IXBody
    {
        public IEnumerable<IXFace> Faces { get; }

        public bool Visible { get; set; }

        public Color? Color { get; set; }

        public IXComponent Component => null;

        public IEnumerable<IXEdge> Edges => throw new NotSupportedException();

        public IXMaterial Material { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public TestBody(TestDocument doc, string name, params double[] facesAreas) : base(doc, name)
        {
            Visible = true;
            Faces = facesAreas.Select((a, i) => new TestFace(this, $"{name}-Face{i + 1}", a)).ToArray();
        }

        public IXMemoryBody Copy() => throw new NotSupportedException();

        public IXCurve[] GetOutline(Vector direction, bool project) => throw new NotSupportedException();
    }
}
