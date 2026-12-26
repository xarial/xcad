//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using NUnit.Framework;
using System;
using System.Linq;
using Xarial.XCad.Geometry.Structures;

namespace Base.Tests
{
    public class TriangleMeshTest
    {
        private static TriangleMesh CreateMesh()
            => new TriangleMesh(new Point[] { new Point(0, 0, 1), new Point(1, 0, 1), new Point(0, 1, 1) },
                new int[] { 0, 1, 2 }, Enumerable.Repeat(new Vector(0, 0, 1), 3).ToArray());

        [Test]
        public void ScaleTest()
        {
            var mesh = CreateMesh();
            var scaled = mesh.Scale(2);

            CollectionAssert.AreEqual(new double[] { 2, 0, 2 }, scaled.Positions[1].ToArray());
            CollectionAssert.AreEqual(new double[] { 1, 0, 1 }, mesh.Positions[1].ToArray());
            Assert.AreSame(mesh, mesh.Scale(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => mesh.Scale(0));
        }

        [Test]
        public void TransformMirrorTest()
        {
            var mirror = new TransformMatrix(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, -1, 0, 0, 0, 0, 1);

            var mesh = CreateMesh().Transform(mirror);

            CollectionAssert.AreEqual(new int[] { 0, 2, 1 }, mesh.TriangleIndices);
            CollectionAssert.AreEqual(new double[] { 0, 0, -1 }, mesh.EnumerateTriangles().Single().Normal.ToArray());
            CollectionAssert.AreEqual(new double[] { 0, 0, -1 }, mesh.Positions[0].ToArray());
        }
    }
}
