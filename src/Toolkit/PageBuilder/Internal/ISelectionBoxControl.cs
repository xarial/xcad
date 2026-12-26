//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.UI.PropertyPage.Base;

namespace Xarial.XCad.Toolkit.PageBuilder.Internal
{
    /// <summary>
    /// Control which displays the objects of <see cref="SelectionBoxHandler"/>
    /// </summary>
    internal interface ISelectionBoxControl : IControl
    {
        /// <summary>
        /// Hides the message displayed with <see cref="IControl.ShowTooltip"/>
        /// </summary>
        void HideTooltip();

        /// <summary>
        /// Called when the displayed objects, their texts or the active state are changed
        /// </summary>
        void OnContentChanged();

        /// <summary>
        /// Called when <see cref="SelectionBoxHandler.Value"/> is changed by the user or by the document
        /// </summary>
        void OnValueChanged();
    }
}
