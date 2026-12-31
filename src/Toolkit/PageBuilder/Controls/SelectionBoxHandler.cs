//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xarial.XCad.Base;
using Xarial.XCad.Toolkit.PageBuilder.Constructors;
using Xarial.XCad.Toolkit.PageBuilder.Internal;
using Xarial.XCad.UI.PropertyPage.Attributes;
using Xarial.XCad.UI.PropertyPage.Services;
using Xarial.XCad.UI.PropertyPage.Structures;
using Xarial.XCad.Utils.PageBuilder.Base;

namespace Xarial.XCad.Toolkit.PageBuilder.Controls
{
    /// <summary>
    /// Objects of the selection box
    /// </summary>
    /// <remarks>
    /// Shared by the selection boxes which are not provided by the CAD system. Box keeps its objects and selects them in <see cref="Documents.IXDocument.Selections"/>.
    /// Selection mark, style and color of <see cref="SelectionBoxOptionsAttribute"/> are not used
    /// </remarks>
    public class SelectionBoxHandler
    {
        /// <summary>
        /// Objects in the order of the selection
        /// </summary>
        public IReadOnlyList<IXSelObject> Items { get; private set; }

        /// <summary>
        /// True if the objects picked by the user are added to this box
        /// </summary>
        public bool IsActive => m_IsSelecting && ReferenceEquals(m_Host.Active, this);

        /// <summary>
        /// Value of the property bound to this box
        /// </summary>
        public object Value { get; private set; }

        private readonly SelectionBoxHost m_Host;
        private readonly ISelectionBoxControl m_Control;
        private readonly IReadOnlyList<SelectionBoxHandler> m_PageBoxes;
        private readonly SelectionBoxOptionsAttribute m_Options;
        private readonly ISelectionCustomFilter m_CustomFilter;
        private readonly Type m_ValueType;
        private readonly Type m_ElementType;
        private readonly bool m_IsMultiple;

        private bool m_IsOpen;
        private bool m_IsSelecting;
        private bool m_HasMissingItems;
        private IReadOnlyList<IXSelObject> m_ValueItems;
        private IReadOnlyList<KeyValuePair<IXSelObject, string>> m_CustomTexts;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="app">Application</param>
        /// <param name="control">Control which displays this box</param>
        /// <param name="pageBoxes">All boxes of the page</param>
        /// <param name="atts">Attributes of the control</param>
        public SelectionBoxHandler(IXApplication app, ISelectionBoxControl control, IReadOnlyList<SelectionBoxHandler> pageBoxes, IAttributeSet atts)
        {
            m_Host = SelectionBoxHost.Get(app);
            m_Control = control;
            m_PageBoxes = pageBoxes;

            Items = Array.Empty<IXSelObject>();
            m_ValueItems = Array.Empty<IXSelObject>();
            m_CustomTexts = Array.Empty<KeyValuePair<IXSelObject, string>>();

            m_ValueType = atts.ContextType;
            m_ElementType = SelectionBoxConstructorHelper.GetElementType(m_ValueType);
            m_IsMultiple = m_ElementType != m_ValueType;

            m_Options = atts.Has<SelectionBoxOptionsAttribute>() ? atts.Get<SelectionBoxOptionsAttribute>() : new SelectionBoxOptionsAttribute();

            if (m_Options.CustomFilter != null)
            {
                m_CustomFilter = Activator.CreateInstance(m_Options.CustomFilter) as ISelectionCustomFilter
                    ?? throw new InvalidCastException($"Specified custom filter of type {m_Options.CustomFilter.FullName} cannot be cast to {typeof(ISelectionCustomFilter).FullName}");
            }
        }

        /// <summary>
        /// Starts the selection when the page is opened
        /// </summary>
        public void Open()
        {
            m_IsOpen = true;

            m_Control.HideTooltip();
            UpdateState();
            ReportMissingItems();
        }

        /// <summary>
        /// Starts or stops the selection after the enabled or visible state of the control is changed
        /// </summary>
        /// <remarks>Objects of the hidden or disabled box are not selected in the document. If there is no other box, picked objects are selected as usual</remarks>
        public void UpdateState()
        {
            var isSelecting = m_IsOpen && m_Control.Enabled && m_Control.Visible;

            if (isSelecting != m_IsSelecting)
            {
                m_IsSelecting = isSelecting;

                if (isSelecting)
                {
                    m_Host.Open(this);
                    m_Host.Select(Items);

                    if (m_Options.Focused || m_Host.Active == null || !IsSamePage(m_Host.Active))
                    {
                        Focus();
                    }
                }
                else
                {
                    m_Host.Close(this);
                }

                NotifyContentChanged();
            }
        }

        /// <summary>
        /// Deselects the objects when the page is closed
        /// </summary>
        public void Close()
        {
            if (m_IsOpen)
            {
                m_IsOpen = false;
                UpdateState();

                Value = null;
                Items = Array.Empty<IXSelObject>();
                m_HasMissingItems = false;
                m_ValueItems = Array.Empty<IXSelObject>();
                m_CustomTexts = Array.Empty<KeyValuePair<IXSelObject, string>>();

                m_Control.HideTooltip();
                NotifyContentChanged();
            }
        }

        /// <summary>
        /// Replaces the objects with the objects of the value
        /// </summary>
        /// <param name="value">Object or collection of objects</param>
        public void SetValue(object value)
        {
            var objects = (m_IsMultiple && value is IEnumerable items ? items.OfType<IXSelObject>() : new object[] { value }.OfType<IXSelObject>()).ToArray();

            Value = value;
            m_ValueItems = objects.Where(o => !(o is IFaultObject)).ToArray();
            m_HasMissingItems = m_ValueItems.Count != objects.Length;

            SetItems(m_ValueItems);

            if (m_IsOpen)
            {
                ReportMissingItems();
            }
        }

        /// <summary>
        /// Activates this box
        /// </summary>
        public void Focus()
        {
            if (m_IsSelecting)
            {
                m_Host.Activate(this);
            }
        }

        /// <summary>
        /// Removes the object from this box
        /// </summary>
        public void Remove(IXSelObject obj)
        {
            var items = Items.ToList();
            var index = items.FindIndex(i => IsSame(i, obj));

            if (index != -1)
            {
                items.RemoveAt(index);
                ChangeItems(items);
            }
        }

        /// <summary>
        /// Removes the objects which are no longer available in the document
        /// </summary>
        internal void RemoveObjects(Predicate<IXSelObject> isRemoved)
        {
            var items = Items.Where(i => !isRemoved.Invoke(i)).ToArray();

            if (items.Length != Items.Count)
            {
                Items = items;
                NotifyValueChanged();
            }
        }

        /// <summary>
        /// Adds the object picked by the user or removes it if it is already in this box
        /// </summary>
        /// <param name="selObject">Picked object</param>
        /// <param name="relatedObjects">Objects to use if the picked object is not supported by this box</param>
        internal void Submit(IXSelObject selObject, IReadOnlyList<IXSelObject> relatedObjects)
        {
            var obj = FindSupported(selObject, relatedObjects);

            if (obj != null)
            {
                if (Contains(obj) && !(m_IsMultiple && m_Options.AllowDuplicateEntity))
                {
                    Remove(obj);
                }
                else
                {
                    m_Control.HideTooltip();

                    var args = new SelectionCustomFilterArguments() { ItemText = GetDefaultText(obj), Filter = true };

                    if (!m_ValueItems.Any(i => IsSame(i, obj)))
                    {
                        m_CustomFilter?.Filter(m_Control, obj, args);
                    }

                    if (args.Filter && !m_Options.AllowSharedEntity && m_PageBoxes.Any(b => !ReferenceEquals(b, this) && b.Contains(obj)))
                    {
                        args.Filter = false;
                        args.Reason = $"'{GetDefaultText(obj)}' is already selected in another box";
                    }

                    if (args.Filter)
                    {
                        SetCustomText(obj, args.ItemText);
                        ChangeItems(m_IsMultiple ? Items.Concat(new IXSelObject[] { obj }).ToArray() : new IXSelObject[] { obj });
                    }
                    else if (!string.IsNullOrEmpty(args.Reason))
                    {
                        m_Control.ShowTooltip("", args.Reason);
                    }
                }
            }
        }

        /// <summary>
        /// Returns the text of the object displayed to the user
        /// </summary>
        public string GetText(IXSelObject obj)
        {
            var text = m_CustomTexts.FirstOrDefault(t => IsSame(t.Key, obj)).Value;
            return string.IsNullOrEmpty(text) ? GetDefaultText(obj) : text;
        }

        internal bool Contains(IXSelObject obj) => Items.Any(i => IsSame(i, obj));

        internal bool IsSamePage(SelectionBoxHandler box) => ReferenceEquals(m_PageBoxes, box.m_PageBoxes);

        internal void NotifyContentChanged() => m_Control.OnContentChanged();

        private void ChangeItems(IReadOnlyList<IXSelObject> items)
        {
            m_Control.HideTooltip();
            SetItems(items);
            NotifyValueChanged();
        }

        private void SetItems(IReadOnlyList<IXSelObject> items)
        {
            var previous = Items;

            Items = items;

            if (m_IsSelecting)
            {
                m_Host.Select(items);
                m_Host.Deselect(previous);
            }

            NotifyContentChanged();
        }

        private void ReportMissingItems()
        {
            if (m_HasMissingItems)
            {
                m_HasMissingItems = false;
                m_Control.ShowTooltip("Missing Items", "Some of the items were missing and excluded from the selection box");
                NotifyValueChanged();
            }
        }

        private void NotifyValueChanged()
        {
            Value = m_IsMultiple ? CreateCollection(Items) : Items.FirstOrDefault();

            NotifyContentChanged();
            m_Control.OnValueChanged();
        }

        private void SetCustomText(IXSelObject obj, string text)
        {
            var texts = m_CustomTexts.Where(t => !IsSame(t.Key, obj)).ToList();

            if (text != GetDefaultText(obj))
            {
                texts.Add(new KeyValuePair<IXSelObject, string>(obj, text));
            }

            m_CustomTexts = texts;
        }

        private string GetDefaultText(IXSelObject obj)
        {
            var name = (obj as IHasName)?.Name;

            if (string.IsNullOrEmpty(name))
            {
                var index = Items.ToList().FindIndex(i => IsSame(i, obj));
                name = $"Entity-{(index != -1 ? index : Items.Count) + 1}";
            }

            var docPath = m_Host.HasSeveralDocuments ? obj.OwnerDocument?.Path : null;

            return string.IsNullOrEmpty(docPath) ? name : $"{name} · {Path.GetFileNameWithoutExtension(docPath)}";
        }

        private IXSelObject FindSupported(IXSelObject selObject, IReadOnlyList<IXSelObject> relatedObjects)
        {
            if (IsSupported(selObject))
            {
                return selObject;
            }
            else
            {
                var supported = relatedObjects.Where(IsSupported).Take(2).ToArray();
                return supported.Length == 1 ? supported[0] : null;
            }
        }

        private bool IsSupported(IXSelObject obj)
            => m_ElementType.IsInstanceOfType(obj) && (!(m_Options.Filters?.Length > 0) || m_Options.Filters.Any(f => f.IsInstanceOfType(obj)));

        private object CreateCollection(IReadOnlyList<IXSelObject> items)
        {
            var array = Array.CreateInstance(m_ElementType, items.Count);

            for (var i = 0; i < items.Count; i++)
            {
                array.SetValue(items[i], i);
            }

            var listType = typeof(List<>).MakeGenericType(m_ElementType);

            if (m_ValueType.IsArray)
            {
                return array;
            }
            else if (m_ValueType.IsAssignableFrom(listType))
            {
                return Activator.CreateInstance(listType, array);
            }
            else if (Activator.CreateInstance(m_ValueType) is IList list)
            {
                foreach (var item in array)
                {
                    list.Add(item);
                }

                return list;
            }
            else
            {
                throw new NotSupportedException($"Collection '{m_ValueType.FullName}' is not supported by the selection box");
            }
        }

        private static bool IsSame(IXSelObject first, IXSelObject second) => ReferenceEquals(first, second) || first.Equals(second);
    }
}
