//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Toolkit.Blazor.Controls
{
    /// <summary>
    /// Message displayed next to the control
    /// </summary>
    internal class BlazorPropertyManagerPageBubble
    {
        /// <summary>
        /// Title of the message
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Text of the message
        /// </summary>
        public string Message { get; }

        internal BlazorPropertyManagerPageBubble(string title, string msg)
        {
            Title = title;
            Message = msg;
        }
    }

    /// <summary>
    /// Control which can display the message
    /// </summary>
    internal interface IBlazorPropertyManagerPageBubbleHost
    {
        /// <summary>
        /// Displayed message or null
        /// </summary>
        BlazorPropertyManagerPageBubble Bubble { get; }

        /// <summary>
        /// Hides the message
        /// </summary>
        void HideBubble();
    }
}
