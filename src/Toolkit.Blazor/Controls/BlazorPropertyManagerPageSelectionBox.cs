//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Collections.Generic;
using Xarial.XCad.Toolkit.PageBuilder.Controls;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.Utils.PageBuilder.Base;
using Xarial.XCad.Utils.PageBuilder.PageElements;

namespace Xarial.XCad.Toolkit.Blazor.Controls
{
    /// <summary>
    /// Selection box for the property of <see cref="IXSelObject"/> type or for the collection of these objects
    /// </summary>
    internal class BlazorPropertyManagerPageSelectionBox : BlazorPropertyManagerPageControl<object>, IBlazorPropertyManagerPageStateHandler, ISelectionBoxControl
    {
        /// <inheritdoc/>
        protected override event ControlValueChangedDelegate<object> ValueChanged;

        /// <inheritdoc cref="SelectionBoxHandler.Items"/>
        public IReadOnlyList<IXSelObject> Items => Handler.Items;

        /// <inheritdoc cref="SelectionBoxHandler.IsActive"/>
        public bool IsActive => Handler.IsActive;

        /// <inheritdoc/>
        public override bool Enabled
        {
            get => base.Enabled;
            set
            {
                base.Enabled = value;
                Handler.UpdateState();
            }
        }

        /// <inheritdoc/>
        public override bool Visible
        {
            get => base.Visible;
            set
            {
                base.Visible = value;
                Handler.UpdateState();
            }
        }

        internal SelectionBoxHandler Handler { get; }

        internal BlazorPropertyManagerPageSelectionBox(IXApplication app, IReadOnlyList<SelectionBoxHandler> pageBoxes,
            IGroup parentGroup, IAttributeSet atts, IMetadata[] metadata)
            : base(app, parentGroup, atts, metadata)
        {
            Handler = new SelectionBoxHandler(app, this, pageBoxes, atts);
        }

        /// <inheritdoc cref="SelectionBoxHandler.GetText"/>
        public string GetText(IXSelObject obj) => Handler.GetText(obj);

        /// <inheritdoc cref="SelectionBoxHandler.Remove"/>
        public void Remove(IXSelObject obj) => Handler.Remove(obj);

        /// <summary>
        /// Activates this box
        /// </summary>
        public override void Focus() => Handler.Focus();

        /// <inheritdoc/>
        protected override object GetSpecificValue() => Handler.Value;

        /// <inheritdoc/>
        protected override void SetSpecificValue(object value) => Handler.SetValue(value);

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Handler.Close();
            }

            base.Dispose(disposing);
        }

        void IBlazorPropertyManagerPageStateHandler.OnPageOpened() => Handler.Open();

        void IBlazorPropertyManagerPageStateHandler.OnPageClosed() => Handler.Close();

        void ISelectionBoxControl.HideTooltip()
        {
        }

        void ISelectionBoxControl.OnContentChanged() => NotifyInvalidated();

        void ISelectionBoxControl.OnValueChanged() => ValueChanged?.Invoke(this, Handler.Value);
    }
}
