//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using SolidWorks.Interop.sldworks;
using System;
using System.Collections.Generic;
using Xarial.XCad.Base;
using Xarial.XCad.Documents.Delegates;
using Xarial.XCad.Documents.Structures;
using Xarial.XCad.Geometry;
using Xarial.XCad.SolidWorks.Utils;

namespace Xarial.XCad.SolidWorks.Documents.EventHandlers
{
    /// <summary>
    /// Handles the objects selected by the user in the graphics view or in the feature manager tree
    /// </summary>
    /// <remarks>SOLIDWORKS notifies after the object is selected. Object is deselected before the event is raised and selected again if the selection is not cancelled</remarks>
    internal class SubmitSelectionEventHandler : SwModelEventsHandler<SubmitSelectionDelegate>
    {
        private ISelectionMgr SelMgr => m_Doc.Model.ISelectionManager;

        internal SubmitSelectionEventHandler(SwDocument doc, ISwApplication app) : base(doc, app)
        {
        }

        protected override void SubscribeAssemblyEvents(AssemblyDoc assm)
        {
            assm.UserSelectionPostNotify += OnUserSelection;
        }

        protected override void SubscribeDrawingEvents(DrawingDoc drw)
        {
            drw.UserSelectionPostNotify += OnUserSelection;
        }

        protected override void SubscribePartEvents(PartDoc part)
        {
            part.UserSelectionPostNotify += OnUserSelection;
        }

        protected override void UnsubscribeAssemblyEvents(AssemblyDoc assm)
        {
            assm.UserSelectionPostNotify -= OnUserSelection;
        }

        protected override void UnsubscribeDrawingEvents(DrawingDoc drw)
        {
            drw.UserSelectionPostNotify -= OnUserSelection;
        }

        protected override void UnsubscribePartEvents(PartDoc part)
        {
            part.UserSelectionPostNotify -= OnUserSelection;
        }

        private int OnUserSelection()
        {
            try
            {
                var selMgr = SelMgr;
                var selIndex = selMgr.GetSelectedObjectCount2(-1);
                var disp = selIndex > 0 ? selMgr.GetSelectedObject6(selIndex, -1) : null;

                if (disp != null)
                {
                    var obj = m_Doc.CreateObjectFromDispatch<SwSelObject>(disp);
                    var selData = CreateSelectData(selMgr, selIndex);
                    var args = new SubmitSelectionArguments(GetRelatedObjects(obj));

                    selMgr.DeSelect2(selIndex, -1);

                    Delegate?.Invoke(m_Doc, obj, args);

                    if (!args.Cancel)
                    {
                        obj.Select(true, selData);
                    }
                }
            }
            catch (Exception ex)
            {
                ((SwApplication)m_App).Logger.Log(ex);
            }

            return HResult.S_OK;
        }

        private ISelectData CreateSelectData(ISelectionMgr selMgr, int selIndex)
        {
            var selData = selMgr.CreateSelectData();

            selData.Mark = selMgr.GetSelectedObjectMark(selIndex);
            selData.View = (View)selMgr.GetSelectedObjectsDrawingView2(selIndex, -1);

            if (selMgr.GetSelectionPoint2(selIndex, -1) is double[] pt)
            {
                selData.X = pt[0];
                selData.Y = pt[1];
                selData.Z = pt[2];
            }

            return selData;
        }

        private IReadOnlyList<IXSelObject> GetRelatedObjects(IXSelObject obj)
        {
            var relatedObjects = new List<IXSelObject>();

            if (obj is IXEntity ent)
            {
                AddRelatedObject(relatedObjects, () => ent.Body);
                AddRelatedObject(relatedObjects, () => ent.Component);
            }

            return relatedObjects;
        }

        private void AddRelatedObject(List<IXSelObject> relatedObjects, Func<IXSelObject> getter)
        {
            try
            {
                var obj = getter.Invoke();

                if (obj != null)
                {
                    relatedObjects.Add(obj);
                }
            }
            catch (Exception ex)
            {
                ((SwApplication)m_App).Logger.Log(ex);
            }
        }
    }
}
