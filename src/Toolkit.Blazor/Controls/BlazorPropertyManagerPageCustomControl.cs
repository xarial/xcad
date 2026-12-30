//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Linq;
using Xarial.XCad.UI.PropertyPage;
using Xarial.XCad.UI.PropertyPage.Attributes;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.Utils.PageBuilder.Base;
using Xarial.XCad.Utils.PageBuilder.PageElements;

namespace Xarial.XCad.Toolkit.Blazor.Controls
{
    /// <summary>
    /// Hosts a custom Razor component for a property decorated with
    /// <see cref="CustomControlAttribute"/>. The component type must implement both
    /// <see cref="Microsoft.AspNetCore.Components.IComponent"/> (it's a real Razor component,
    /// typically a .razor file) and <see cref="IXCustomControl"/>
    /// </summary>
    internal class BlazorPropertyManagerPageCustomControl : BlazorPropertyManagerPageControl<object>
    {
        protected override event ControlValueChangedDelegate<object> ValueChanged;

        /// <summary>
        /// Type of the custom control, from <see cref="CustomControlAttribute.ControlType"/>
        /// </summary>
        public Type ComponentType { get; }

        private IXCustomControl m_Instance;
        private object m_PendingValue;
        private bool m_HasPendingValue;

        public BlazorPropertyManagerPageCustomControl(IXApplication app, IGroup parentGroup, IAttributeSet atts, IMetadata[] metadata)
            : base(app, parentGroup, atts, metadata)
        {
            ComponentType = atts.Get<CustomControlAttribute>().ControlType;

            if (!typeof(IXCustomControl).IsAssignableFrom(ComponentType))
            {
                throw new InvalidCastException(
                    $"{ComponentType.FullName} must implement {typeof(IXCustomControl).FullName}");
            }
        }

        /// <summary>
        /// Connects the rendered component and assigns the current value to it
        /// </summary>
        /// <param name="instance">Rendered component</param>
        internal void AttachInstance(IXCustomControl instance)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (!ReferenceEquals(m_Instance, instance))
            {
                DetachInstance(m_Instance);

                m_Instance = instance;
                m_Instance.ValueChanged += OnInstanceValueChanged;

                if (m_HasPendingValue)
                {
                    m_Instance.Value = m_PendingValue;
                    m_PendingValue = null;
                    m_HasPendingValue = false;
                }
            }

            if (Metadata?.Any() == true)
            {
                foreach (var md in Metadata)
                {
                    m_Instance.SetMetadata(md.Value);
                }
            }
        }

        /// <summary>
        /// Disconnects the component which is no longer rendered (e.g. page is closed, control is hidden or another tab is activated)
        /// </summary>
        /// <param name="instance">Component to disconnect</param>
        /// <remarks>Value is preserved and assigned to the next component. Component which is not currently attached is ignored</remarks>
        internal void DetachInstance(IXCustomControl instance)
        {
            if (instance != null && ReferenceEquals(m_Instance, instance))
            {
                m_Instance.ValueChanged -= OnInstanceValueChanged;

                m_PendingValue = m_Instance.Value;
                m_HasPendingValue = true;

                m_Instance = null;
            }
        }

        private void OnInstanceValueChanged(IXCustomControl sender, object newValue)
        {
            NotifyInvalidated();
            ValueChanged?.Invoke(this, newValue);
        }

        protected override object GetSpecificValue()
            => m_Instance != null ? m_Instance.Value : m_PendingValue;

        protected override void SetSpecificValue(object value)
        {
            if (m_Instance != null)
            {
                m_Instance.Value = value;
            }
            else
            {
                m_PendingValue = value;
                m_HasPendingValue = true;
            }

            NotifyInvalidated();
        }
    }
}
