//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Inventor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xarial.XCad.Base;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Delegates;
using Xarial.XCad.Documents.Structures;
using Xarial.XCad.Graphics;
using Xarial.XCad.Inventor.Utils;

namespace Xarial.XCad.Inventor.Documents
{
    internal class AiSelectionSet : IXSelectionRepository
    {
        public IXSelObject this[string name] => throw new NotImplementedException();

        public int Count => SelectSet.Count;

        public event NewSelectionDelegate NewSelection
        {
            add
            {
                SubscribeSelectSetChangeIfNeeded();
                m_NewSelection += value;
            }
            remove
            {
                m_NewSelection -= value;
                UnsubscribeSelectSetChangeIfNeeded();
            }
        }

        public event ClearSelectionDelegate ClearSelection
        {
            add
            {
                SubscribeSelectSetChangeIfNeeded();
                m_ClearSelection += value;
            }
            remove
            {
                m_ClearSelection -= value;
                UnsubscribeSelectSetChangeIfNeeded();
            }
        }

        public event SubmitSelectionDelegate SubmitSelection
        {
            add
            {
                if (m_SubmitSelection == null)
                {
                    m_UserInputEvents = m_Doc.OwnerApplication.Application.CommandManager.UserInputEvents;
                    m_UserInputEvents.OnSelect += OnUserSelect;
                }

                m_SubmitSelection += value;
            }
            remove
            {
                m_SubmitSelection -= value;

                if (m_SubmitSelection == null && m_UserInputEvents != null)
                {
                    m_UserInputEvents.OnSelect -= OnUserSelect;
                    m_UserInputEvents = null;
                }
            }
        }

        private NewSelectionDelegate m_NewSelection;
        private ClearSelectionDelegate m_ClearSelection;
        private SubmitSelectionDelegate m_SubmitSelection;

        private UserInputEvents m_UserInputEvents;

        private readonly AiDocument m_Doc;
        private readonly IEqualityComparer<Document> m_DocumentEqualityComparer;

        private SelectSet SelectSet => m_Doc.Document.SelectSet;

        internal AiSelectionSet(AiDocument doc) 
        {
            m_Doc = doc;
            m_DocumentEqualityComparer = new AiDocumentPointerEqualityComparer();
        }

        public void AddRange(IEnumerable<IXSelObject> ents, CancellationToken cancellationToken)
        {
            var coll = m_Doc.OwnerApplication.Application.TransientObjects.CreateObjectCollection();

            foreach (IAiSelObject ent in ents)
            {
                if (ent.Dispatch is IAiArtificialEntity) 
                {
                    throw new NotSupportedException();
                }

                coll.Add(ent.Dispatch);
            }

            SelectSet.SelectMultiple(coll);
        }

        public void Clear() => SelectSet.Clear();

        public IEnumerable Filter(bool reverseOrder, params RepositoryFilterQuery[] filters)
        {
            throw new NotImplementedException();
        }

        public IEnumerator<IXSelObject> GetEnumerator()
        {
            foreach (var disp in SelectSet) 
            {
                yield return m_Doc.OwnerApplication.CreateObjectFromDispatch<AiSelObject>(disp, m_Doc);
            }
        }

        public T PreCreate<T>() where T : IXSelObject
        {
            throw new NotImplementedException();
        }

        public IXSelCallout PreCreateCallout()
        {
            throw new NotImplementedException();
        }

        public void RemoveRange(IEnumerable<IXSelObject> ents, CancellationToken cancellationToken)
        {
            foreach (IAiSelObject ent in ents) 
            {
                SelectSet.Remove(ent.Dispatch);
            }
        }

        public void ReplaceRange(IEnumerable<IXSelObject> ents, CancellationToken cancellationToken)
        {
            Clear();
            AddRange(ents, cancellationToken);
        }

        public bool TryGet(string name, out IXSelObject ent)
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private void SubscribeSelectSetChangeIfNeeded()
        {
            if (m_NewSelection == null && m_ClearSelection == null)
            {
                m_Doc.Document.DocumentEvents.OnChangeSelectSet += OnChangeSelectSet;
            }
        }

        private void UnsubscribeSelectSetChangeIfNeeded()
        {
            if (m_NewSelection == null && m_ClearSelection == null)
            {
                try
                {
                    m_Doc.Document.DocumentEvents.OnChangeSelectSet -= OnChangeSelectSet;
                }
                catch (Exception ex)
                {
                    m_Doc.OwnerApplication.Logger.Log(ex);
                }
            }
        }

        private void OnUserSelect(ObjectsEnumerator justSelectedEntities, ref ObjectCollection moreSelectedEntities,
            SelectionDeviceEnum selectionDevice, Point modelPosition, Point2d viewPosition, View view)
        {
            try
            {
                if (m_DocumentEqualityComparer.Equals(m_Doc.OwnerApplication.Application.ActiveDocument, m_Doc.Document))
                {
                    foreach (var disp in justSelectedEntities.Cast<object>().ToArray())
                    {
                        SubmitObject(disp);
                    }
                }
            }
            catch (Exception ex)
            {
                m_Doc.OwnerApplication.Logger.Log(ex);
            }
        }

        private void SubmitObject(object disp)
        {
            var obj = m_Doc.OwnerApplication.CreateObjectFromDispatch<AiSelObject>(disp, m_Doc);
            var isSelected = obj.IsSelected;

            if (isSelected)
            {
                SelectSet.Remove(disp);
            }

            var args = new SubmitSelectionArguments(Array.Empty<IXSelObject>());

            m_SubmitSelection?.Invoke(m_Doc, obj, args);

            if (!args.Cancel && isSelected)
            {
                obj.Select(true);
            }
        }

        private void OnChangeSelectSet(EventTimingEnum beforeOrAfter, NameValueMap context, out HandlingCodeEnum handlingCode)
        {
            if (beforeOrAfter == EventTimingEnum.kAfter)
            {
                try
                {
                    var count = SelectSet.Count;

                    if (count > 0)
                    {
                        var lastSelObj = SelectSet[count];
                        var obj = m_Doc.OwnerApplication.CreateObjectFromDispatch<AiSelObject>(lastSelObj, m_Doc);
                        m_NewSelection?.Invoke(m_Doc, obj);
                    }
                    else
                    {
                        m_ClearSelection?.Invoke(m_Doc);
                    }
                }
                catch (Exception ex)
                {
                    m_Doc.OwnerApplication.Logger.Log(ex);
                }
            }

            handlingCode = HandlingCodeEnum.kEventHandled;
        }
    }
}
