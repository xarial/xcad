//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Toolkit.Blazor.Controls
{
    /// <summary>
    /// Control which is notified when its page is opened and closed
    /// </summary>
    internal interface IBlazorPropertyManagerPageStateHandler
    {
        /// <summary>
        /// Called when the page is opened and all controls have their values
        /// </summary>
        void OnPageOpened();

        /// <summary>
        /// Called when the page is closed
        /// </summary>
        void OnPageClosed();
    }
}
