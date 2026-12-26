//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Collections.Generic;
using Xarial.XCad.Toolkit.Blazor.Controls;
using Xarial.XCad.Toolkit.PageBuilder.Internal;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.Utils.PageBuilder.Attributes;
using Xarial.XCad.Utils.PageBuilder.Base;

namespace Xarial.XCad.Toolkit.Blazor.Constructors
{
    /// <summary>
    /// Creates <see cref="BlazorPropertyManagerPageSelectionBox"/>
    /// </summary>
    [DefaultType(typeof(IXSelObject))]
    [DefaultType(typeof(IEnumerable<IXSelObject>))]
    internal class BlazorPropertyManagerPageSelectionBoxConstructor : BlazorPropertyManagerPageBaseControlConstructor<BlazorPropertyManagerPageSelectionBox>
    {
        private readonly List<SelectionBoxHandler> m_PageBoxes;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="app">Application</param>
        internal BlazorPropertyManagerPageSelectionBoxConstructor(IXApplication app)
            : base(app)
        {
            m_PageBoxes = new List<SelectionBoxHandler>();
        }

        /// <inheritdoc/>
        protected override BlazorPropertyManagerPageSelectionBox Create(IGroup parentGroup, IAttributeSet atts, IMetadata[] metadata, ref int numberOfUsedIds)
        {
            var box = new BlazorPropertyManagerPageSelectionBox(m_App, m_PageBoxes, parentGroup, atts, metadata);
            m_PageBoxes.Add(box.Handler);
            return box;
        }
    }
}
