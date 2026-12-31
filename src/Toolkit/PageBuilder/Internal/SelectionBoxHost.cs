//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Enums;
using Xarial.XCad.Documents.Structures;
using Xarial.XCad.Toolkit.PageBuilder.Controls;

namespace Xarial.XCad.Toolkit.PageBuilder.Internal
{
    /// <summary>
    /// Selection boxes of all pages opened in the application
    /// </summary>
    /// <remarks>
    /// Objects picked by the user are passed to the box which was activated last. Objects of all boxes are selected in their documents.
    /// Documents are collected once when the first page is opened and tracked afterwards, as reading all documents (e.g. components of the large assembly) can be slow
    /// </remarks>
    internal class SelectionBoxHost
    {
        private static readonly ConditionalWeakTable<IXApplication, SelectionBoxHost> m_Hosts = new ConditionalWeakTable<IXApplication, SelectionBoxHost>();

        internal static SelectionBoxHost Get(IXApplication app) => m_Hosts.GetValue(app, a => new SelectionBoxHost(a));

        /// <summary>
        /// Box which receives the objects picked by the user or null
        /// </summary>
        internal SelectionBoxHandler Active => m_Activated.LastOrDefault();

        internal bool HasSeveralDocuments => m_Docs.Count(IsVisible) > 1;

        private readonly IXApplication m_App;
        private readonly List<SelectionBoxHandler> m_Boxes;
        private readonly List<SelectionBoxHandler> m_Activated;
        private readonly List<IXDocument> m_Docs;

        private bool m_IsTracking;

        private SelectionBoxHost(IXApplication app)
        {
            m_App = app;
            m_Boxes = new List<SelectionBoxHandler>();
            m_Activated = new List<SelectionBoxHandler>();
            m_Docs = new List<IXDocument>();
        }

        internal void Open(SelectionBoxHandler box)
        {
            var isNewPage = !m_Boxes.Any(box.IsSamePage);

            if (!m_IsTracking)
            {
                m_IsTracking = true;
                m_App.Documents.DocumentActivated += OnDocumentActivated;

                foreach (var doc in m_App.Documents.Where(d => d.IsCommitted && IsVisible(d)).ToArray())
                {
                    AddDocument(doc);
                }
            }

            m_Boxes.Add(box);

            if (m_Boxes.Count == 1)
            {
                m_Docs.ForEach(Subscribe);
            }

            if (isNewPage)
            {
                foreach (var doc in m_Docs)
                {
                    var others = doc.Selections.Where(o => !Contains(o)).ToArray();

                    if (others.Any())
                    {
                        doc.Selections.RemoveRange(others, CancellationToken.None);
                    }
                }
            }
        }

        internal void Close(SelectionBoxHandler box)
        {
            var isActive = ReferenceEquals(Active, box);

            m_Boxes.Remove(box);
            m_Activated.Remove(box);

            Deselect(box.Items);

            if (!m_Boxes.Any())
            {
                m_Docs.ForEach(Unsubscribe);
            }

            if (isActive)
            {
                Active?.NotifyContentChanged();
            }
        }

        internal void Activate(SelectionBoxHandler box)
        {
            var previous = Active;

            if (!ReferenceEquals(previous, box))
            {
                m_Activated.Remove(box);
                m_Activated.Add(box);

                previous?.NotifyContentChanged();
                box.NotifyContentChanged();
            }
        }

        /// <summary>
        /// Selects the objects in their documents
        /// </summary>
        /// <remarks>Object which cannot be selected (e.g. suppressed or hidden) stays in the box</remarks>
        internal void Select(IReadOnlyList<IXSelObject> objects)
        {
            foreach (var obj in objects.Where(o => m_Docs.Any(d => d.Equals(o.OwnerDocument))).ToArray())
            {
                try
                {
                    if (!obj.IsSelected)
                    {
                        obj.Select(true);
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"Failed to select the object of the selection box: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Deselects the objects which do not belong to any box
        /// </summary>
        internal void Deselect(IReadOnlyList<IXSelObject> objects)
        {
            foreach (var doc in m_Docs.ToArray())
            {
                var docObjects = objects.Where(o => doc.Equals(o.OwnerDocument) && !Contains(o) && o.IsSelected).ToArray();

                if (docObjects.Any())
                {
                    doc.Selections.RemoveRange(docObjects, CancellationToken.None);
                }
            }
        }

        private bool Contains(IXSelObject obj) => m_Boxes.Any(b => b.Contains(obj));

        private bool IsVisible(IXDocument doc) => !doc.State.HasFlag(DocumentState_e.Hidden);

        private void AddDocument(IXDocument doc)
        {
            m_Docs.Add(doc);
            doc.Destroyed += OnDestroyed;
        }

        private void Subscribe(IXDocument doc)
        {
            doc.Selections.SubmitSelection += OnSubmitSelection;
            doc.Selections.ClearSelection += OnClearSelection;
            doc.Rebuilt += OnRebuilt;
        }

        private void Unsubscribe(IXDocument doc)
        {
            doc.Selections.SubmitSelection -= OnSubmitSelection;
            doc.Selections.ClearSelection -= OnClearSelection;
            doc.Rebuilt -= OnRebuilt;
        }

        private void SelectObjects(IXDocument doc)
            => Select(m_Boxes.SelectMany(b => b.Items).Where(o => doc.Equals(o.OwnerDocument)).ToArray());

        private void NotifyDocumentsChanged()
        {
            foreach (var box in m_Boxes.ToArray())
            {
                box.NotifyContentChanged();
            }
        }

        private void OnSubmitSelection(IXDocument doc, IXSelObject selObject, SubmitSelectionArguments args)
        {
            if (!args.Cancel && Active != null)
            {
                args.Cancel = true;
                Active.Submit(selObject, args.RelatedObjects);
                SelectObjects(doc);
            }
        }

        private void OnClearSelection(IXDocument doc) => SelectObjects(doc);

        private void OnRebuilt(IXDocument doc)
        {
            foreach (var box in m_Boxes.ToArray())
            {
                box.RemoveObjects(o => doc.Equals(o.OwnerDocument) && !o.IsAlive);
            }

            SelectObjects(doc);
        }

        private void OnDocumentActivated(IXDocument doc)
        {
            if (!m_Docs.Any(d => d.Equals(doc)))
            {
                AddDocument(doc);

                if (m_Boxes.Any())
                {
                    Subscribe(doc);
                    NotifyDocumentsChanged();
                }
            }
        }

        private void OnDestroyed(IXDocument doc)
        {
            m_Docs.Remove(doc);
            doc.Destroyed -= OnDestroyed;

            if (m_Boxes.Any())
            {
                Unsubscribe(doc);
            }

            foreach (var box in m_Boxes.ToArray())
            {
                box.RemoveObjects(o => doc.Equals(o.OwnerDocument));
            }

            NotifyDocumentsChanged();
        }
    }
}
