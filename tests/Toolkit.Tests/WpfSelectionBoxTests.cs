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
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Xarial.XCad;
using Xarial.XCad.Base;
using Xarial.XCad.Documents;
using Xarial.XCad.Geometry;
using Xarial.XCad.Toolkit.Services;
using Xarial.XCad.Toolkit.Windows.UI.PropertyPage;
using Xarial.XCad.Toolkit.Windows.UI.PropertyPage.Toolkit.Templates;
using Xarial.XCad.UI.PropertyPage.Services;

namespace Toolkit.Tests
{
    [Apartment(ApartmentState.STA)]
    public class WpfSelectionBoxTests
    {
        public class DataModel
        {
            public IXBody Body { get; set; }
            public List<IXBody> Bodies { get; set; }
        }

        private class TestPage : WpfPropertyManagerPage<DataModel>
        {
            public TestPage(IXApplication app, IServiceProvider svcProvider) : base(app, svcProvider)
            {
            }

            protected override void ShowPage(DataModel model, PropertyManagerPageLayout layout, string name) => UpdateLayout();

            protected override void ClosePage(bool cancel) => HandleClosed(cancel);

            public void UpdateLayout()
            {
                Layout.Measure(new Size(300, 400));
                Layout.Arrange(new Rect(0, 0, 300, 400));
                Layout.UpdateLayout();
            }

            public IReadOnlyList<T> Find<T>()
                where T : DependencyObject
            {
                UpdateLayout();
                return Find<T>(Layout).ToArray();
            }

            private static IEnumerable<T> Find<T>(DependencyObject parent)
                where T : DependencyObject
            {
                for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
                {
                    var child = VisualTreeHelper.GetChild(parent, i);

                    if (child is T elem)
                    {
                        yield return elem;
                    }

                    foreach (var subElem in Find<T>(child))
                    {
                        yield return subElem;
                    }
                }
            }
        }

        private SelectionBoxHandlerTests.Document m_Doc;
        private TestPage m_Page;

        [SetUp]
        public void Setup()
        {
            m_Doc = new SelectionBoxHandlerTests.Document("C:\\Doc1.sldprt");

            var docs = new Mock<IXDocumentRepository>();
            docs.Setup(d => d.GetEnumerator()).Returns(() => new List<IXDocument>() { m_Doc.Mock.Object }.GetEnumerator());

            var app = new Mock<IXApplication>();
            app.Setup(a => a.Documents).Returns(docs.Object);

            var svcProvider = new Mock<IServiceProvider>();
            svcProvider.Setup(s => s.GetService(typeof(IXLogger))).Returns(new Mock<IXLogger>().Object);
            svcProvider.Setup(s => s.GetService(typeof(IIconsCreator))).Returns(new Mock<IIconsCreator>().Object);
            svcProvider.Setup(s => s.GetService(typeof(IHelpLinkHandler))).Returns(new Mock<IHelpLinkHandler>().Object);

            m_Page = new TestPage(app.Object, svcProvider.Object);
        }

        [Test]
        public void SelectAndRemoveTest()
        {
            var body1 = m_Doc.CreateObject<IXBody>("Body1").Object;
            var body2 = m_Doc.CreateObject<IXBody>("Body2").Object;
            var body3 = m_Doc.CreateObject<IXBody>("Body3").Object;

            var model = new DataModel() { Bodies = new List<IXBody>() { body1, body2 } };
            m_Page.Show(model);

            CollectionAssert.AreEqual(new IXSelObject[] { body1, body2 }, m_Doc.Selected);
            CollectionAssert.IsSubsetOf(new string[] { "Body1", "Body2" }, GetTexts());

            m_Doc.Pick(body3);
            Assert.AreSame(body3, model.Body);

            m_Doc.Pick(body3);
            Assert.IsNull(model.Body);

            var text = m_Page.Find<TextBlock>().First(t => t.Text == "Body1");
            text.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.MouseDownEvent });

            m_Doc.Pick(body3);
            Assert.IsNull(model.Body);
            CollectionAssert.AreEqual(new IXBody[] { body1, body2, body3 }, model.Bodies);

            m_Page.Find<Button>().Single(b => GetTexts(b).Contains("Body2")).Command.Execute(null);
            CollectionAssert.AreEqual(new IXBody[] { body1, body3 }, model.Bodies);
            CollectionAssert.DoesNotContain(GetTexts(), "Body2");

            m_Page.Close(false);
            CollectionAssert.IsEmpty(m_Doc.Selected);
            Assert.IsTrue(m_Doc.Pick(body1));
            CollectionAssert.AreEqual(new IXBody[] { body1, body3 }, model.Bodies);

            m_Page.Show(new DataModel());
            CollectionAssert.DoesNotContain(GetTexts(), "Body1");
        }

        [Test]
        public void MessageTest()
        {
            var body = m_Doc.CreateObject<IXBody>("Body1").Object;

            m_Page.Show(new DataModel() { Bodies = new List<IXBody>() { body } });
            m_Doc.Pick(body);

            Assert.IsTrue(GetTexts().Any(t => t.Contains("already selected")));
        }

        private IReadOnlyList<string> GetTexts() => m_Page.Find<TextBlock>().Where(t => t.Visibility == Visibility.Visible).Select(t => t.Text).ToArray();

        private IReadOnlyList<string> GetTexts(Button btn) => ((DockPanel)btn.Parent).Children.OfType<TextBlock>().Select(t => t.Text).ToArray();
    }
}
