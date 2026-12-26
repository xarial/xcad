//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xarial.XCad;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Delegates;
using Xarial.XCad.Documents.Enums;
using Xarial.XCad.Documents.Structures;
using Xarial.XCad.Features;
using Xarial.XCad.Geometry;
using Xarial.XCad.Toolkit.PageBuilder.Controls;
using Xarial.XCad.UI.PropertyPage.Attributes;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.UI.PropertyPage.Services;
using Xarial.XCad.UI.PropertyPage.Structures;
using Xarial.XCad.Utils.PageBuilder.Base;

namespace Toolkit.Tests
{
    public class SelectionBoxHandlerTests
    {
        public class RefuseFilter : ISelectionCustomFilter
        {
            public void Filter(IControl selBox, IXSelObject selection, SelectionCustomFilterArguments args)
            {
                args.Filter = false;
                args.Reason = "Refused";
            }
        }

        private class ControlMock : ISelectionBoxControl
        {
            public event ControlObjectValueChangedDelegate ValueChanged { add { } remove { } }

            public IMetadata[] Metadata => null;
            public bool Enabled { get; set; } = true;
            public bool Visible { get; set; } = true;
            public int Id => 0;
            public object Tag => null;
            public Type ValueType => typeof(object);

            public string Message { get; private set; }
            public int ValueChangesCount { get; private set; }

            public void ShowTooltip(string title, string msg) => Message = msg;
            public void HideTooltip() => Message = null;
            public void OnContentChanged() { }
            public void OnValueChanged() => ValueChangesCount++;

            public object GetValue() => null;
            public void SetValue(object value) { }
            public void Update() { }
            public void Focus() { }
            public void Dispose() { }
        }

        internal class Document
        {
            public Mock<IXDocument> Mock { get; }
            public List<IXSelObject> Selected { get; }

            private readonly Mock<IXSelectionRepository> m_Selections;

            public Document(string path)
            {
                Selected = new List<IXSelObject>();

                m_Selections = new Mock<IXSelectionRepository>();
                m_Selections.Setup(s => s.GetEnumerator()).Returns(() => Selected.ToList().GetEnumerator());
                m_Selections.Setup(s => s.RemoveRange(It.IsAny<IEnumerable<IXSelObject>>(), It.IsAny<CancellationToken>()))
                    .Callback<IEnumerable<IXSelObject>, CancellationToken>((o, t) => Selected.RemoveAll(o.Contains));

                Mock = new Mock<IXDocument>();
                Mock.Setup(d => d.Path).Returns(path);
                Mock.Setup(d => d.IsCommitted).Returns(true);
                Mock.Setup(d => d.Selections).Returns(m_Selections.Object);
                Mock.Setup(d => d.Equals(It.IsAny<IXObject>())).Returns<IXObject>(o => ReferenceEquals(o, Mock.Object));
            }

            public Mock<T> CreateObject<T>(string name)
                where T : class, IXSelObject, IHasName
            {
                var obj = new Mock<T>();
                obj.Setup(o => o.Name).Returns(name);
                obj.Setup(o => o.IsAlive).Returns(true);
                obj.Setup(o => o.OwnerDocument).Returns(Mock.Object);
                obj.Setup(o => o.IsSelected).Returns(() => Selected.Contains(obj.Object));
                obj.Setup(o => o.Select(true)).Callback(() => Selected.Add(obj.Object));
                obj.Setup(o => o.Equals(It.IsAny<IXObject>())).Returns<IXObject>(o => ReferenceEquals(o, obj.Object));
                return obj;
            }

            public bool Pick(IXSelObject obj, params IXSelObject[] relatedObjects)
            {
                var args = new SubmitSelectionArguments(relatedObjects);
                m_Selections.Raise(s => s.SubmitSelection += null, Mock.Object, obj, args);
                return !args.Cancel;
            }

            public void Clear()
            {
                Selected.Clear();
                m_Selections.Raise(s => s.ClearSelection += null, Mock.Object);
            }

            public void Rebuild() => Mock.Raise(d => d.Rebuilt += null, Mock.Object);

            public void Destroy() => Mock.Raise(d => d.Destroyed += null, Mock.Object);
        }

        private List<IXDocument> m_Docs;
        private Mock<IXDocumentRepository> m_DocsMock;
        private Mock<IXApplication> m_App;
        private Document m_Doc;
        private IXBody m_Body1;
        private IXBody m_Body2;

        [SetUp]
        public void Setup()
        {
            m_Doc = new Document("C:\\Doc1.sldprt");
            m_Docs = new List<IXDocument>() { m_Doc.Mock.Object };

            m_DocsMock = new Mock<IXDocumentRepository>();
            m_DocsMock.Setup(d => d.Count).Returns(() => m_Docs.Count);
            m_DocsMock.Setup(d => d.GetEnumerator()).Returns(() => m_Docs.ToList().GetEnumerator());

            m_App = new Mock<IXApplication>();
            m_App.Setup(a => a.Documents).Returns(m_DocsMock.Object);

            m_Body1 = m_Doc.CreateObject<IXBody>("Body1").Object;
            m_Body2 = m_Doc.CreateObject<IXBody>("Body2").Object;
        }

        [Test]
        public void SubmitTest()
        {
            var page = new List<SelectionBoxHandler>();
            var single = CreateBox<IXBody>(page, out var singleCtrl);
            var multiple = CreateBox<List<IXBody>>(page, out _);

            Assert.IsTrue(m_Doc.Pick(m_Body1));

            m_Doc.Selected.Add(m_Body2);
            page.ForEach(b => b.Open());

            CollectionAssert.IsEmpty(m_Doc.Selected);
            Assert.IsTrue(single.IsActive);

            Assert.IsFalse(m_Doc.Pick(m_Body1));
            m_Doc.Pick(m_Body2);

            Assert.AreSame(m_Body2, single.Value);
            Assert.AreEqual(2, singleCtrl.ValueChangesCount);
            CollectionAssert.AreEqual(new IXSelObject[] { m_Body2 }, m_Doc.Selected);

            multiple.Focus();
            Assert.IsFalse(single.IsActive);

            m_Doc.Pick(m_Body1);
            CollectionAssert.AreEqual(new IXBody[] { m_Body1 }, (List<IXBody>)multiple.Value);

            m_Doc.Pick(m_Body1);
            CollectionAssert.IsEmpty((List<IXBody>)multiple.Value);
            CollectionAssert.AreEqual(new IXSelObject[] { m_Body2 }, m_Doc.Selected);

            page.ForEach(b => b.Close());

            CollectionAssert.IsEmpty(m_Doc.Selected);
            Assert.IsTrue(m_Doc.Pick(m_Body1));
        }

        [Test]
        public void SubmitRefusedTest()
        {
            var page = new List<SelectionBoxHandler>();
            var first = CreateBox<IXBody>(page, out _);
            var second = CreateBox<IXBody>(page, out var secondCtrl);
            var filtered = CreateBox<IXBody>(page, out var filteredCtrl, new SelectionBoxOptionsAttribute(typeof(RefuseFilter)));
            page.ForEach(b => b.Open());

            m_Doc.Pick(m_Body1);
            second.Focus();
            m_Doc.Pick(m_Body1);

            Assert.IsNull(second.Value);
            StringAssert.Contains("already selected", secondCtrl.Message);

            filtered.Focus();
            m_Doc.Pick(m_Body2);

            Assert.IsNull(filtered.Value);
            Assert.AreEqual("Refused", filteredCtrl.Message);

            filteredCtrl.Enabled = false;
            Assert.IsFalse(m_Doc.Pick(m_Body2));

            CollectionAssert.AreEqual(new IXSelObject[] { m_Body1 }, m_Doc.Selected);
            Assert.AreSame(m_Body1, first.Value);
        }

        [Test]
        public void SubmitRelatedTest()
        {
            var page = new List<SelectionBoxHandler>();
            var box = CreateBox<IXBody>(page, out _);
            box.Open();

            var feat = m_Doc.CreateObject<IXFeature>("Feature1").Object;

            Assert.IsFalse(m_Doc.Pick(feat));
            Assert.IsNull(box.Value);

            m_Doc.Pick(feat, m_Body1, m_Body2);
            Assert.IsNull(box.Value);

            m_Doc.Pick(feat, m_Body1);
            Assert.AreSame(m_Body1, box.Value);
        }

        [Test]
        public void DocumentChangesTest()
        {
            var page = new List<SelectionBoxHandler>();
            var box = CreateBox<IXBody[]>(page, out var ctrl);

            var isAlive = true;
            var body = m_Doc.CreateObject<IXBody>("Body3");
            body.Setup(b => b.IsAlive).Returns(() => isAlive);

            box.SetValue(new IXBody[] { m_Body1, body.Object });
            box.Open();

            Assert.AreEqual(0, ctrl.ValueChangesCount);
            Assert.AreEqual("Body1", box.GetText(m_Body1));

            m_Doc.Clear();
            CollectionAssert.AreEqual(new IXSelObject[] { m_Body1, body.Object }, m_Doc.Selected);

            isAlive = false;
            m_Doc.Rebuild();
            CollectionAssert.AreEqual(new IXBody[] { m_Body1 }, (IXBody[])box.Value);

            var doc2 = new Document("C:\\Doc2.sldprt");
            m_Docs.Add(doc2.Mock.Object);
            m_DocsMock.Raise(d => d.DocumentActivated += null, doc2.Mock.Object);

            var body2 = doc2.CreateObject<IXBody>("Body4").Object;
            doc2.Pick(body2);

            CollectionAssert.AreEqual(new IXBody[] { m_Body1, body2 }, (IXBody[])box.Value);
            CollectionAssert.AreEqual(new IXSelObject[] { body2 }, doc2.Selected);
            Assert.AreEqual("Body4 \u00b7 Doc2", box.GetText(body2));

            m_Docs.Remove(doc2.Mock.Object);
            doc2.Destroy();

            CollectionAssert.AreEqual(new IXBody[] { m_Body1 }, (IXBody[])box.Value);
        }

        [Test]
        public void HiddenDocumentTest()
        {
            var comp = new Document("C:\\Comp1.sldprt");
            comp.Mock.Setup(d => d.State).Returns(DocumentState_e.Hidden);
            m_Docs.Add(comp.Mock.Object);

            var box = CreateBox<IXBody>(new List<SelectionBoxHandler>(), out _);
            box.Open();

            Assert.IsTrue(comp.Pick(comp.CreateObject<IXBody>("Body3").Object));
            Assert.AreEqual("Body1", box.GetText(m_Body1));
        }

        [Test]
        public void DocumentsReadOnceTest()
        {
            var box = CreateBox<IXBody>(new List<SelectionBoxHandler>(), out _);
            box.Open();
            box.Close();

            var doc2 = new Document("C:\\Doc2.sldprt");
            m_DocsMock.Raise(d => d.DocumentActivated += null, doc2.Mock.Object);
            m_Doc.Destroy();

            box.Open();
            m_DocsMock.Verify(d => d.GetEnumerator(), Times.Once());

            var body = doc2.CreateObject<IXBody>("Body3").Object;
            Assert.IsFalse(doc2.Pick(body));
            Assert.AreSame(body, box.Value);
            Assert.IsTrue(m_Doc.Pick(m_Body1));
        }

        [Test]
        public void ReplacedSelectionTest()
        {
            var box = CreateBox<List<IXBody>>(new List<SelectionBoxHandler>(), out _);
            box.Open();

            m_Doc.Pick(m_Body1);
            m_Doc.Selected.Clear();
            m_Doc.Pick(m_Body2);

            CollectionAssert.AreEquivalent(new IXSelObject[] { m_Body1, m_Body2 }, m_Doc.Selected);
        }

        [Test]
        public void NotSelectableTest()
        {
            var body = m_Doc.CreateObject<IXBody>("");
            body.Setup(b => b.Select(true)).Throws(new Exception("Failed to select"));

            var box = CreateBox<List<IXBody>>(new List<SelectionBoxHandler>(), out _);
            box.SetValue(new List<IXBody>() { m_Body1, body.Object });
            box.Open();

            CollectionAssert.AreEqual(new IXSelObject[] { m_Body1 }, m_Doc.Selected);
            CollectionAssert.AreEqual(new IXSelObject[] { m_Body1, body.Object }, box.Items);
            Assert.AreEqual("Entity-2", box.GetText(body.Object));

            box.Close();
            CollectionAssert.IsEmpty(m_Doc.Selected);
        }

        [Test]
        public void SeveralPagesTest()
        {
            var page1 = new List<SelectionBoxHandler>();
            var box1 = CreateBox<IXBody>(page1, out _);
            var page2 = new List<SelectionBoxHandler>();
            var box2 = CreateBox<IXBody>(page2, out _);

            box1.Open();
            m_Doc.Pick(m_Body1);

            box2.Open();
            Assert.IsTrue(box2.IsActive);
            Assert.IsFalse(box1.IsActive);

            m_Doc.Pick(m_Body1);
            Assert.AreSame(m_Body1, box2.Value);

            box2.Close();
            Assert.IsTrue(box1.IsActive);
            CollectionAssert.AreEqual(new IXSelObject[] { m_Body1 }, m_Doc.Selected);
        }

        private SelectionBoxHandler CreateBox<T>(List<SelectionBoxHandler> page, out ControlMock ctrl, SelectionBoxOptionsAttribute opts = null)
        {
            var atts = new Mock<IAttributeSet>();
            atts.Setup(a => a.ContextType).Returns(typeof(T));
            atts.Setup(a => a.Has<SelectionBoxOptionsAttribute>()).Returns(opts != null);
            atts.Setup(a => a.Get<SelectionBoxOptionsAttribute>()).Returns(opts);

            ctrl = new ControlMock();

            var box = new SelectionBoxHandler(m_App.Object, ctrl, page, atts.Object);
            page.Add(box);
            return box;
        }
    }
}
