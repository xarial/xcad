//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Xarial.XCad.Toolkit.PageBuilder.Controls;
using Xarial.XCad.Toolkit.Services;
using Xarial.XCad.Toolkit.Windows.UI.PropertyPage.Toolkit.Templates;
using Xarial.XCad.Toolkit.Windows.UI.Wpf;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.Utils.PageBuilder.Base;
using Xarial.XCad.Utils.PageBuilder.PageElements;

namespace Xarial.XCad.Toolkit.Windows.UI.PropertyPage.Toolkit.Controls
{
    internal class WpfPropertyManagerPageSelectionBoxItem
    {
        public string Text { get; }
        public ICommand RemoveCommand { get; }

        internal WpfPropertyManagerPageSelectionBoxItem(string text, Action remove)
        {
            Text = text;
            RemoveCommand = new RelayCommand(remove);
        }
    }

    internal class WpfPropertyManagerPageSelectionBox : WpfPropertyManagerPageControl<object>, ISelectionBoxControl
    {
        public override DataTemplate Template { get; }

        public IReadOnlyList<WpfPropertyManagerPageSelectionBoxItem> Items { get; private set; }

        public bool IsActive => Handler.IsActive;

        public string Message { get; private set; }

        public ICommand FocusCommand { get; }

        public override bool Enabled
        {
            get => base.Enabled;
            set
            {
                base.Enabled = value;
                Handler.UpdateState();
            }
        }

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

        protected override event ControlValueChangedDelegate<object> ValueChanged;

        private readonly WpfPropertyManagerPagePage m_ParentPage;

        public WpfPropertyManagerPageSelectionBox(IGroup parentGroup, IIconsCreator iconConv,
            IXApplication app, IReadOnlyList<SelectionBoxHandler> pageBoxes, IAttributeSet atts, IMetadata[] metadata)
            : base(parentGroup, atts, metadata, iconConv)
        {
            Handler = new SelectionBoxHandler(app, this, pageBoxes, atts);
            Items = Array.Empty<WpfPropertyManagerPageSelectionBoxItem>();
            FocusCommand = new RelayCommand(Focus);

            m_ParentPage = parentGroup.FindParentPage();
            m_ParentPage.PageShown += OnPageShown;
            m_ParentPage.PageClosed += OnPageClosed;

            Template = ControlTemplates.SelectionBox;
        }

        public override void Focus() => Handler.Focus();

        public override void ShowTooltip(string title, string msg)
            => SetMessage(string.Join(Environment.NewLine, new string[] { title, msg }.Where(t => !string.IsNullOrEmpty(t))));

        void ISelectionBoxControl.HideTooltip() => SetMessage("");

        void ISelectionBoxControl.OnContentChanged()
        {
            Items = Handler.Items.Select(i => new WpfPropertyManagerPageSelectionBoxItem(Handler.GetText(i), () => Handler.Remove(i))).ToArray();

            NotifyPropertyChanged(nameof(Items));
            NotifyPropertyChanged(nameof(IsActive));
        }

        void ISelectionBoxControl.OnValueChanged() => ValueChanged?.Invoke(this, Handler.Value);

        protected override object GetSpecificValue() => Handler.Value;

        protected override void SetSpecificValue(object value) => Handler.SetValue(value);

        private void SetMessage(string message)
        {
            Message = message;
            NotifyPropertyChanged(nameof(Message));
        }

        private void OnPageShown(WpfPropertyManagerPagePage page) => Handler.Open();

        private void OnPageClosed(WpfPropertyManagerPagePage page) => Handler.Close();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                m_ParentPage.PageShown -= OnPageShown;
                m_ParentPage.PageClosed -= OnPageClosed;

                Handler.Close();

                base.Dispose(disposing);
            }
        }
    }
}
