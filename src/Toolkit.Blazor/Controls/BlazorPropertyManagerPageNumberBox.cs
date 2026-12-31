//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Globalization;
using Xarial.XCad.Documents;
using Xarial.XCad.UI.PropertyPage.Attributes;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.UI.PropertyPage.Enums;
using Xarial.XCad.Utils.PageBuilder.Base;
using Xarial.XCad.Utils.PageBuilder.PageElements;

namespace Xarial.XCad.Toolkit.Blazor.Controls
{
    /// <summary>
    /// Number box control
    /// </summary>
    internal class BlazorPropertyManagerPageNumberBox : BlazorPropertyManagerPageControl<object>
    {
        private const string DEFAULT_TEXT = "0";
        private const string USER_VALUE_FORMAT = "G12";

        protected override event ControlValueChangedDelegate<object> ValueChanged;

        /// <summary>
        /// Last successfully parsed value. Not updated while <see cref="IsInvalid"/> is true -
        /// the model keeps its last valid value until the user types something parseable again
        /// </summary>
        public object Value => m_Value;

        /// <summary>
        /// Raw text currently shown in the box - may be non-numeric while the user is mid-edit
        /// </summary>
        public string Text => m_Text;

        /// <summary>
        /// True when <see cref="Text"/> could not be parsed as a number or the value is out of the range
        /// </summary>
        public bool IsInvalid { get; private set; }

        /// <summary>
        /// Abbreviation of the units <see cref="Text"/> is displayed in or null
        /// </summary>
        /// <remarks><see cref="Value"/> is always in the system units</remarks>
        public string Unit => m_Options?.Units switch
        {
            NumberBoxUnitType_e.Length => Units?.GetLengthAbbreviation(),
            NumberBoxUnitType_e.Angle => Units?.GetAngleAbbreviation(),
            NumberBoxUnitType_e.Time => Units?.GetTimeAbbreviation(),
            _ => null
        };

        private IXUnits Units => m_App.Documents.Active?.Units;

        private object m_Value;
        private string m_Text;

        private readonly IXApplication m_App;
        private readonly Type m_ValueType;
        private readonly NumberBoxOptionsAttribute m_Options;

        public BlazorPropertyManagerPageNumberBox(IXApplication app, IGroup parentGroup, IAttributeSet atts, IMetadata[] metadata)
            : base(app, parentGroup, atts, metadata)
        {
            m_App = app;
            m_ValueType = atts.ContextType;
            m_Text = DEFAULT_TEXT;

            if (atts.Has<NumberBoxOptionsAttribute>())
            {
                var opts = atts.Get<NumberBoxOptionsAttribute>();

                if (opts.Units != 0)
                {
                    m_Options = opts;
                }
            }
        }

        internal void SetTextFromUi(string text)
        {
            object value;
            bool isValid;

            try
            {
                value = ToSystemValue(text);
                isValid = IsInRange(value);
            }
            catch 
            {
                value = null;
                isValid = false;
            }
            
            m_Text = text;

            if (isValid)
            {
                IsInvalid = false;

                if (!Equals(m_Value, value))
                {
                    m_Value = value;
                    NotifyInvalidated();
                    ValueChanged?.Invoke(this, value);
                    return;
                }
            }
            else
            {
                IsInvalid = true;
            }

            NotifyInvalidated();
        }

        internal void Increment() => Step(1);

        internal void Decrement() => Step(-1);

        private object ToSystemValue(string text)
            => HasFactor
                ? Convert.ChangeType(Convert.ToDouble(text) / GetFactor(), m_ValueType)
                : Convert.ChangeType(text, m_ValueType);

        private string ToUserText(object value)
            => HasFactor
                ? (Convert.ToDouble(value) * GetFactor()).ToString(USER_VALUE_FORMAT)
                : value?.ToString();

        private bool HasFactor => m_Options?.Units == NumberBoxUnitType_e.Length || m_Options?.Units == NumberBoxUnitType_e.Angle || m_Options?.Units == NumberBoxUnitType_e.Time;

        private double GetFactor()
        {
            var units = Units;

            if (units != null)
            {
                switch (m_Options.Units)
                {
                    case NumberBoxUnitType_e.Length:
                        return units.GetLengthConversionFactor();

                    case NumberBoxUnitType_e.Angle:
                        return units.GetAngleConversionFactor();

                    case NumberBoxUnitType_e.Time:
                        return units.GetTimeConversionFactor();
                }
            }

            return 1;
        }

        private bool IsInRange(object value)
        {
            if (m_Options != null)
            {
                var number = Convert.ToDouble(value);

                return m_Options.Inclusive
                    ? number >= m_Options.Minimum && number <= m_Options.Maximum
                    : number > m_Options.Minimum && number < m_Options.Maximum;
            }
            else
            {
                return true;
            }
        }

        private void Step(int direction)
        {
            if (m_Options != null)
            {
                var number = Convert.ToDouble(m_Value ?? 0) + direction * m_Options.Increment;

                SetTextFromUi(ToUserText(Convert.ChangeType(number, m_ValueType)));
                return;
            }

            decimal current;

            try
            {
                current = m_Value != null ? Convert.ToDecimal(m_Value, CultureInfo.InvariantCulture) : 0m;
            }
            catch
            {
                current = 0m;
            }

            SetTextFromUi((current + direction).ToString(CultureInfo.InvariantCulture));
        }

        protected override object GetSpecificValue() => Value;

        protected override void SetSpecificValue(object value)
        {
            m_Value = Convert.ChangeType(value ?? DEFAULT_TEXT, m_ValueType);
            m_Text = ToUserText(m_Value);
            IsInvalid = false;
            NotifyInvalidated();
        }
    }
}
