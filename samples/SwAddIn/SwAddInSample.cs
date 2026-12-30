//*********************************************************************
//xCAD
//Copyright(C) 2020 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SwAddIn.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using Xarial.XCad;
using Xarial.XCad.Annotations;
using Xarial.XCad.Base;
using Xarial.XCad.Base.Attributes;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Enums;
using Xarial.XCad.Documents.Extensions;
using Xarial.XCad.Documents.Structures;
using Xarial.XCad.Enums;
using Xarial.XCad.Extensions;
using Xarial.XCad.Features;
using Xarial.XCad.Features.CustomFeature;
using Xarial.XCad.Geometry;
using Xarial.XCad.Geometry.Structures;
using Xarial.XCad.Geometry.Wires;
using Xarial.XCad.Graphics;
using Xarial.XCad.Reflection;
using Xarial.XCad.Sketch;
using Xarial.XCad.SolidWorks;
using Xarial.XCad.SolidWorks.Annotations;
using Xarial.XCad.SolidWorks.Data;
using Xarial.XCad.SolidWorks.Documents;
using Xarial.XCad.SolidWorks.Features;
using Xarial.XCad.SolidWorks.Geometry;
using Xarial.XCad.SolidWorks.Geometry.Primitives;
using Xarial.XCad.SolidWorks.Graphics;
using Xarial.XCad.SolidWorks.Services;
using Xarial.XCad.SolidWorks.Sketch;
using Xarial.XCad.SolidWorks.UI;
using Xarial.XCad.SolidWorks.UI.Commands.Attributes;
using Xarial.XCad.SolidWorks.UI.PropertyPage;
using Xarial.XCad.Toolkit.Extensions;
using Xarial.XCad.Toolkit.Graphics;
using Xarial.XCad.UI;
using Xarial.XCad.UI.Commands;
using Xarial.XCad.UI.Commands.Attributes;
using Xarial.XCad.UI.Commands.Enums;
using Xarial.XCad.UI.Commands.Structures;
using Xarial.XCad.UI.Enums;
using Xarial.XCad.UI.PropertyPage;
using Xarial.XCad.UI.PropertyPage.Attributes;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.UI.PropertyPage.Enums;
using Xarial.XCad.UI.TaskPane.Attributes;
using Xarial.XToolkit;
using Xarial.XToolkit.Wpf.Utils;
using static SwAddInExample.PmpData;

namespace SwAddInExample
{
    [ComVisible(true)]
    public class SwDefaultCalloutBaseHandler : SwCalloutBaseHandler
    {
    }

    [ComVisible(true)]
    public class SwDefaultTriadHandler : SwTriadHandler
    {
    }

    [ComVisible(true)]
    public class SwDefaultDragArrowHandler : SwDragArrowHandler
    {
    }

    [ComVisible(true)]
    public class SwDefaultPropertyManagerPageHandler : SwPropertyManagerPageHandler 
    {
    }

    public class CustomGraphicsToggle
    {
        public event Action<bool> EnabledChanged;

        public bool Enabled
        {
            get => m_Enabled;
            set
            {
                m_Enabled = value;
                EnabledChanged?.Invoke(value);
            }
        }

        private bool m_Enabled;
    }

    [ComVisible(true)]
    [LockedPage(LockPageStrategy_e.Restorable)]
    [PageButtons(PageButtons_e.Okay | PageButtons_e.Cancel | PageButtons_e.Pushpin)]
    public class DynamicSketchBasedObjectData : SwPropertyManagerPageHandler
    {
        [Tab(nameof(TabData1.OnClicked))]
        public class TabData1 
        {
            public class GroupData1 
            {
                public double Number { get; set; }
            }

            public GroupData1 Group1 { get; }

            private readonly ISwApplication m_App;

            public TabData1(ISwApplication app) 
            {
                m_App = app;
                Group1 = new GroupData1();
            }

            private void OnClicked()
            {
                const int swCommands_Point = 72;

                m_App.Sw.RunCommand(swCommands_Point, "");
            }
        }

        [Tab(nameof(TabData2.OnClicked))]
        public class TabData2
        {
            public class GroupData2
            {
                public double Number { get; set; }
            }

            public GroupData2 Group2 { get; }

            private readonly ISwApplication m_App;

            private readonly Mouse m_Mouse;

            public TabData2(ISwApplication app)
            {
                m_App = app;
                m_App.Documents.Active.Selections.NewSelection += OnNewSelection;

                m_Mouse = ((ISwModelView)m_App.Documents.Active.ModelViews.Active).View.GetMouse();
                m_Mouse.MouseLBtnUpNotify += OnMouseLBtnUpNotify;

                Group2 = new GroupData2();
            }

            private int OnMouseLBtnUpNotify(int X, int Y, int WParam)
            {
                var ptsCount = ((ISwDocument)m_App.Documents.Active).Model.SketchManager.ActiveSketch.GetSketchPointsCount2();
                System.Diagnostics.Trace.WriteLine(ptsCount);
                return 0;
            }

            private void OnNewSelection(IXDocument doc, IXSelObject selObject)
            {
            }

            private void OnClicked()
            {
                const int swCommands_Point = 72;

                m_App.Sw.RunCommand(swCommands_Point, "");
            }
        }

        public TabData1 Tab1 { get; }

        public TabData2 Tab2 { get; }

        public DynamicSketchBasedObjectData(ISwApplication app) 
        {
            Tab1 = new TabData1(app);
            Tab2 = new TabData2(app);
        }
    }

    [ComVisible(true)]
    [Guid("3078E7EF-780E-4A70-9359-172D90FAAED2")]
    public class SwAddInSample : SwAddInEx
    {
        public class DefaultCalloutHandlerProvider : ICalloutHandlerProvider
        {
            public SwCalloutBaseHandler CreateHandler(ISwApplication app)
                => new SwDefaultCalloutBaseHandler();
        }

        public class DefaultPropertyPageHandlerProvider : IPropertyPageHandlerProvider
        {
            public SwPropertyManagerPageHandler CreateHandler(ISwApplication app, Type handlerType)
                => new SwDefaultPropertyManagerPageHandler();
        }

        public class DefaultTriadHandlerProvider : ITriadHandlerProvider
        {
            public SwTriadHandler CreateHandler(ISwApplication app)
                => new SwDefaultTriadHandler();
        }

        public class DefaultDragArrowHandlerProvider : IDragArrowHandlerProvider
        {
            public SwDragArrowHandler CreateHandler(ISwApplication app)
                => new SwDefaultDragArrowHandler();
        }

        public class DictionaryControl : IControlDescriptor
        {
            public string DisplayName { get; set; }
            public string Description { get; set; }
            public string Name { get; set; }
            public IXImage Icon { get; set; }
            public Type DataType { get; set; }
            public Xarial.XCad.UI.PropertyPage.Base.IAttribute[] Attributes { get; set; }

            public object GetValue(object context)
            {
                var dict = (Dictionary<string, object>)context;
                
                if (!dict.TryGetValue(Name, out object val)) 
                {
                    val = Activator.CreateInstance(DataType);
                }

                return val;
            }

            public void SetValue(object context, object value)
            {
                var dict = (Dictionary<string, object>)context;
                dict[Name] = value;
            }
        }
        
        public class TextControlDescriptor : IControlDescriptor
        {
            public string DisplayName => "Text";
            public string Description => "Text";
            public string Name => "Text";

            public IXImage Icon => null;

            public Type DataType => typeof(string);

            public Xarial.XCad.UI.PropertyPage.Base.IAttribute[] Attributes => null;

            private string m_Text;

            public TextControlDescriptor(string text) 
            {
                m_Text = text;
            }

            public object GetValue(object context)
            {
                ((StringBuilder)context).Clear();
                ((StringBuilder)context).Append(m_Text);
                return m_Text;
            }

            public void SetValue(object context, object value)
            {
                m_Text = value?.ToString();
                ((StringBuilder)context).Clear();
                ((StringBuilder)context).Append(m_Text);
            }
        }

        [Icon(typeof(Resources), nameof(Resources.xarial))]
        public enum Commands_e 
        {
            [Icon(typeof(Resources), nameof(Resources.xarial))]
            OpenDoc,

            ShowPmPage,

            ShowToggleGroupPage,

            [Icon(typeof(Resources), nameof(Resources.xarial))]
            [CommandItemInfo(WorkspaceTypes_e.Part)]
            ShowPmPageMacroFeature,

            [Icon(typeof(Resources), nameof(Resources.xarial))]
            RecordView,

            [Icon(typeof(Resources), nameof(Resources.horizontal))]
            CreateBox,

            [Icon(typeof(Resources), nameof(Resources.vertical))]
            WatchDimension,

            WatchCustomProperty,

            CreateModelView,

            CreateFeatMgrView,

            CreatePopup,

            CreateTaskPane,

            HandleSelection,

            ShowTooltip,

            ShowPmpComboBox,

            GetMassPrps,

            GetBoundingBox,

            CreateCallout,

            CreateTriad,

            CreateDragArrow,

            CreateFlatPattern,

            CreateDrawing,

            CreateCoordinateSystem,

            GetPreview,

            InsertPicture,

            HandleAddEvents,

            ReplaceCompDoc,

            ToggleCustomGraphics,

            Custom
        }

        [Icon(typeof(Resources), nameof(Resources.xarial))]
        public class MyTooltipSpec : ITooltipSpec
        {
            public string Title { get; }
            public string Message { get; }
            public System.Drawing.Point Position { get; }
            public TooltipArrowPosition_e ArrowPosition { get; }

            public string LinkName { get; }
            public string Link { get; }

            internal MyTooltipSpec(string title, string msg, System.Drawing.Point pt, TooltipArrowPosition_e arrPos, string linkName, string link)
            {
                Title = title;
                Message = msg;
                Position = pt;
                ArrowPosition = arrPos;
                LinkName = linkName;
                Link = link;
            }
        }

        [Title("Sample Context Menu")]
        //[ContextMenuCommandGroupInfo(25, typeof(IXSketchPicture))]
        //[SwContextMenuCommandGroupInfo(25, swSelectType_e.swSelANNOTATIONTABLES)]
        public enum ContextMenuCommands_e 
        {
            Command1,

            Command2
        }

        [Icon(typeof(Resources), nameof(Resources.xarial))]
        [Title("Sample Task Pane")]
        public enum TaskPaneButtons_e 
        {
            [Icon(typeof(Resources), nameof(Resources.xarial))]
            Button1,

            [Title("Second Button")]
            Button2,

            [TaskPaneStandardIcon(Xarial.XCad.UI.TaskPane.Enums.TaskPaneStandardIcons_e.Options)]
            Button3
        }

        [Title(typeof(Resources), nameof(Resources.TabName))]
        public enum Commands3_3 
        {
            [CommandItemInfo(true, true, WorkspaceTypes_e.AllDocuments, true)]
            Command1
        }

        private IXPropertyPage<PmpMacroFeatData> m_MacroFeatPage;
        private PmpMacroFeatData m_MacroFeatPmpData;
        private PmpComboBoxData m_PmpComboBoxData;

        private ISwPropertyManagerPage<PmpData> m_Page;
        private ISwPropertyManagerPage<ToggleGroupPmpData> m_ToggleGroupPage;
        private ISwPropertyManagerPage<PmpComboBoxData> m_ComboBoxPage;
        private ToggleGroupPmpData m_TogglePageData;

        private PmpData m_Data;

        private IXCalloutBase m_Callout;

        private readonly CustomGraphicsToggle m_CustomGraphicsToggle;

        [CommandGroupInfo(1)]
        public enum RootCommands1_e 
        {
            RootCmd1,
            //Cmd2,
            //Cmd5
        }

        [CommandGroupInfo(2, "", 0, WorkspaceTypes_e.All)]
        [CommandGroupParent(typeof(RootCommands1_e))]
        public enum SubCommands1_e
        {
            SubCmd1,
            SubCmd2
        }

        [CommandGroupInfo(-1, "", 1, WorkspaceTypes_e.All)]
        [CommandGroupParent(typeof(RootCommands1_e))]
        public enum SubCommands2_e
        {
            SubCmd3,
            SubCmd4,
            SubCmd7,
            SubCmd8
        }

        [CommandGroupInfo(-1, "", 2, WorkspaceTypes_e.All)]
        [CommandGroupParent(typeof(RootCommands1_e))]
        public enum SubCommands3_e
        {
            SubCmd9,
            SubCmd10,
        }

        [Title("Main Menu")]
        public enum MainCommands1_e 
        {
        }

        [CommandGroupInfo(2)]
        [CommandGroupParent(typeof(MainCommands1_e))]
        public enum Commands3_e
        {
            Cmd9,
            Cmd10
        }

        private readonly Xarial.XToolkit.Helpers.AssemblyResolver m_AssmResolver;

        public SwAddInSample() 
        {
            m_CustomGraphicsToggle = new CustomGraphicsToggle();

            m_AssmResolver = new Xarial.XToolkit.Helpers.AssemblyResolver(AppDomain.CurrentDomain, "xCAD.NET");
            m_AssmResolver.RegisterAssemblyReferenceResolver(
                new Xarial.XToolkit.Reflection.LocalFolderReferencesResolver(System.IO.Path.GetDirectoryName(typeof(SwAddInSample).Assembly.Location),
                Xarial.XToolkit.Reflection.AssemblyMatchFilter_e.Culture | Xarial.XToolkit.Reflection.AssemblyMatchFilter_e.PublicKeyToken | Xarial.XToolkit.Reflection.AssemblyMatchFilter_e.Version,
                "xCAD.NET Local Folder"));
        }

        private IXPropertyPage<DynamicSketchBasedObjectData> m_DynamicSketchBasedObjectPage;

        public override void OnConnect()
        {
            //CommandManager.AddCommandGroup<MainCommands1_e>();
            //CommandManager.AddCommandGroup<Commands3_e>().CommandClick += OnCommandClick;

            CommandManager.AddCommandGroup<RootCommands1_e>();
            CommandManager.AddCommandGroup<SubCommands1_e>();
            CommandManager.AddCommandGroup<SubCommands2_e>();
            CommandManager.AddCommandGroup<SubCommands3_e>();

            try
            {
                CommandManager.AddCommandGroup(new CommandGroupSpec(99)
                {
                    Title = "Group 1",
                    Commands = new CommandSpec[]
                    {
                    new CommandSpec(1)
                    {
                        Title = "Cmd1",
                        HasMenu = true,
                        HasToolbar = true,
                        HasRibbon = true,
                        RibbonTextStyle = RibbonTabTextDisplay_e.TextBelow,
                        SupportedWorkspace = WorkspaceTypes_e.All
                    },
                    new CommandSpec(4)
                    {
                        Title = "Cmd2",
                        HasMenu = true,
                        HasToolbar = true,
                        HasRibbon = true,
                        RibbonTextStyle = RibbonTabTextDisplay_e.TextBelow,
                        SupportedWorkspace = WorkspaceTypes_e.All
                    },
                    new CommandSpec(5)
                    {
                        Title = "Cmd3",
                        HasMenu = true,
                        HasToolbar = true,
                        HasRibbon = true,
                        RibbonTextStyle = RibbonTabTextDisplay_e.TextBelow,
                        SupportedWorkspace = WorkspaceTypes_e.All
                    }
                    }
                });

                var cmdsGroup = CommandManager.AddCommandGroup<Commands_e>();

                cmdsGroup.CommandClick += OnCommandClick;
                cmdsGroup.CommandStateResolve += OnCommandStateResolve;

                CommandManager.AddContextMenu<ContextMenuCommands_e, IXFace>().CommandClick += OnContextMenuCommandClick;

                CommandManager.AddCommandGroup<Commands3_3>().CommandClick += OnCommands3Click;

                Application.Documents.RegisterHandler<SwDocHandler>(() => new SwDocHandler(this, m_CustomGraphicsToggle));

                Application.Documents.DocumentActivated += OnDocumentActivated;

                m_ToggleGroupPage = this.CreatePage<ToggleGroupPmpData>();
                m_ToggleGroupPage.Closed += OnToggleGroupPageClosed;

                m_DynamicSketchBasedObjectPage = this.CreatePage<DynamicSketchBasedObjectData>();

                m_MacroFeatPage = this.CreatePage<PmpMacroFeatData>();
                m_MacroFeatPage.Closed += OnClosed;

                m_ComboBoxPage = this.CreatePage<PmpComboBoxData>();
                m_ComboBoxPage.Closed += OnComboBoxPageClosed;
            }
            catch 
            {
                Debug.Assert(false);
            }
        }

        private void OnCommandClick(Commands3_e spec)
        {
        }

        private void OnCommands3Click(Commands3_3 spec)
        {
        }

        private void OnComboBoxPageClosed(PageCloseReasons_e reason)
        {
        }

        private void OnDocumentActivated(IXDocument doc)
        {
        }

        private void OnToggleGroupPageClosed(PageCloseReasons_e reason)
        {
        }

        private void OnPageClosed(PageCloseReasons_e reason)
        {
            var data = m_Data;
        }

        private void OnContextMenuCommandClick(ContextMenuCommands_e spec)
        {
        }

        private void OnClosed(PageCloseReasons_e reason)
        {
            if (reason == PageCloseReasons_e.Okay) 
            {
                var feat = Application.Documents.Active.Features.CreateCustomFeature<SimpleMacroFeature>();
                //var feat = Application.Documents.Active.Features.CreateCustomFeature<SampleMacroFeature, PmpMacroFeatData>(m_MacroFeatPmpData);
                var lastFeat = (IXCustomFeature)Application.Documents.Active.Features.Last();
                var defType = lastFeat.DefinitionType;
            }
        }

        private ISwDimension m_WatchedDim;
        private ISwCustomProperty m_WatchedPrp;

        private void WatchDimension() 
        {
            if (m_WatchedDim == null)
            {
                m_WatchedDim = Application.Documents.Active.Dimensions["D1@Sketch1"];
                m_WatchedDim.ValueChanged += OnDimValueChanged;
            }
            else 
            {
                m_WatchedDim.ValueChanged -= OnDimValueChanged;
                m_WatchedDim = null;
            }
        }

        private void OnDimValueChanged(IXDimension dim, double newVal)
        {
        }

        private void WatchCustomProperty() 
        {
            m_WatchedPrp = Application.Documents.Active.Properties["Test"];
            m_WatchedPrp.ValueChanged += OnPropertyValueChanged;
        }

        private void OnPropertyValueChanged(Xarial.XCad.Data.IXProperty prp, object newValue)
        {
        }

        private TransformMatrix m_ViewTransform;
        private ISwPopupWindow<WpfWindow> m_Window;
        private IXCustomPanel<WpfUserControl> m_FeatMgrTab;

        private void OnCommandClick(Commands_e spec)
        {
            try
            {
                switch (spec)
                {
                    case Commands_e.OpenDoc:

                        //(Application.Documents.Active.Model as AssemblyDoc).FileDropPreNotify += SwAddInSample_FileDropPreNotify;
                        var doc = Application.Documents.PreCreate<IXDocument>();
                        doc.Path = @"C:\Users\artem\OneDrive\xCAD\TestData\Assembly2\TopAssem.SLDASM";
                        doc.State = DocumentState_e.Rapid;
                        doc.Commit();
                        break;

                    case Commands_e.ShowPmPage:
                        if (m_Page != null) 
                        {
                            m_Page.Navigate -= OnNavigate;
                            m_Page.KeystrokeHook -= OnPageKeystrokeHook;
                            m_Page.Preview -= OnPagePreview;
                            m_Page.Closed -= OnPageClosed;
                        }
                        m_Page = this.CreatePage<PmpData>();
                        m_Page.Closed += OnPageClosed;
                        m_Page.Navigate += OnNavigate;
                        m_Page.KeystrokeHook += OnPageKeystrokeHook;
                        m_Page.Preview += OnPagePreview;
                        m_Data = new PmpData()
                        {
                            CoordSystem = Application.Documents.Active.Selections.OfType<IXCoordinateSystem>().FirstOrDefault()
                        };
                        m_Data.Lists.ItemsSourceComboBox = m_Data.Lists.Source[1];
                        m_Page.Show(m_Data);
                        m_Page.DataChanged += OnPageDataChanged;
                        break;

                    case Commands_e.ShowToggleGroupPage:
                        m_ToggleGroupPage.Show(m_TogglePageData ?? (m_TogglePageData = new ToggleGroupPmpData()));
                        break;

                    case Commands_e.ShowPmPageMacroFeature:
                        m_MacroFeatPmpData = new PmpMacroFeatData() { Text = "ABC", Number = 0.1 };
                        m_MacroFeatPage.Show(m_MacroFeatPmpData);
                        break;

                    case Commands_e.RecordView:
                        var view = (Application.Documents.Active as IXDocument3D).ModelViews.Active;

                        if (m_ViewTransform == null)
                        {
                            m_ViewTransform = view.Transform;
                            Application.Sw.SendMsgToUser("Recorded");
                        }
                        else
                        {
                            view.Transform = m_ViewTransform;
                            view.Update();
                            m_ViewTransform = null;
                            Application.Sw.SendMsgToUser("Restored");
                        }
                        break;

                    case Commands_e.CreateBox:
                        Application.Documents.Active.Features.InsertCustomFeature<BoxMacroFeatureEditor, BoxMacroFeatureData, BoxPage>();
                        //Application.Documents.Active.Features.InsertCustomFeature(typeof(BoxMacroFeatureEditor), null);
                        break;

                    case Commands_e.WatchDimension:
                        WatchDimension();
                        break;

                    case Commands_e.WatchCustomProperty:
                        WatchCustomProperty();
                        break;

                    case Commands_e.CreateModelView:
                        this.CreateDocumentTabWpf<WpfUserControl>(Application.Documents.Active);
                        //this.CreateDocumentTabWinForm<WinUserControl>(Application.Documents.Active);
                        //this.CreateDocumentTabWinForm<ComUserControl>(Application.Documents.Active);
                        break;

                    case Commands_e.CreateFeatMgrView:
                        m_FeatMgrTab = this.CreateFeatureManagerTab<WpfUserControl>(Application.Documents.Active);
                        m_FeatMgrTab.Activated += OnFeatureManagerTabActivated;

                        foreach (var comp in Application.Documents.Active.Selections.OfType<IXComponent>())
                        {
                            this.CreateFeatureManagerTab<WpfUserControl>((ISwDocument)comp.ReferencedDocument);
                        }

                        //this.CreateDocumentTabWinForm<WinUserControl>(Application.Documents.Active);
                        //this.CreateDocumentTabWinForm<ComUserControl>(Application.Documents.Active);
                        break;

                    case Commands_e.CreatePopup:
                        var showWpf = true;
                        var dock = PopupDock_e.Center;

                        if (showWpf)
                        {
                            m_Window?.Close();
                            m_Window = this.CreatePopupWpfWindow<WpfWindow>();
                            m_Window.Closed += OnWindowClosed;
                            m_Window.Show(dock);
                        }
                        else 
                        {
                            var winForm = this.CreatePopupWinForm<WinForm>();
                            winForm.ShowDialog(dock);
                        }
                        break;

                    case Commands_e.CreateTaskPane:
                        var tp = this.CreateTaskPaneWpf<WpfUserControl, TaskPaneButtons_e>();
                        tp.ButtonClick += OnButtonClick;
                        //this.CreateTaskPaneWinForm<WinUserControl>();
                        //this.CreateTaskPaneWinForm<ComUserControl>();
                        break;

                    case Commands_e.HandleSelection:
                        Application.Documents.Active.Selections.NewSelection += OnNewSelection;
                        Application.Documents.Active.Selections.ClearSelection += OnClearSelection;
                        break;

                    case Commands_e.ShowTooltip:
                        var modelView = (Application.Documents.Active as IXDocument3D).ModelViews.Active;
                        var pt = new System.Drawing.Point(modelView.ScreenRect.Left, modelView.ScreenRect.Top);
                        Application.ShowTooltip(new MyTooltipSpec("xCAD", "Test Message", pt, TooltipArrowPosition_e.LeftTop, "Site...", "https://xarial.com"));
                        break;

                    case Commands_e.ShowPmpComboBox:
                        m_PmpComboBoxData = new PmpComboBoxData();
                        m_ComboBoxPage.Show(m_PmpComboBoxData);
                        break;

                    case Commands_e.GetMassPrps:

                        var visOnly = true;
                        var relToCoordSys = "Coordinate System1";
                        var userUnits = true;

                        var massPrps = ((ISwAssembly)Application.Documents.Active).Evaluation.PreCreateMassProperty();
                        massPrps.Scope = Application.Documents.Active.Selections.OfType<IXComponent>().ToArray();
                        massPrps.VisibleOnly = visOnly;
                        massPrps.UserUnits = userUnits;
                        if (!string.IsNullOrEmpty(relToCoordSys))
                        {
                            massPrps.RelativeTo = ((ISwCoordinateSystem)Application.Documents.Active.Features[relToCoordSys]).Transform;
                        }
                        massPrps.Commit();
                        var cog = massPrps.CenterOfGravity;
                        var dens = massPrps.Density;
                        var mass = massPrps.Mass;
                        var moi = massPrps.MomentOfInertia;
                        var paoi = massPrps.PrincipalAxesOfInertia;
                        var pmoi = massPrps.PrincipalMomentOfInertia;
                        var surfArea = massPrps.SurfaceArea;
                        var volume = massPrps.Volume;
                        break;

                    case Commands_e.GetBoundingBox:
                        GetBoundingBox();
                        break;

                    case Commands_e.CreateCallout:
                        if (m_Callout == null)
                        {
                            var doc1 = (ISwDocument3D)Application.Documents.Active;

                            if (doc1.Selections.Any())
                            {
                                var selCallout = doc1.Selections.PreCreateCallout();
                                selCallout.Owner = doc1.Selections.First();
                                m_Callout = selCallout;
                            }
                            else
                            {
                                var callout = doc1.Graphics.PreCreateCallout();
                                callout.Location = new Point(0.1, 0.1, 0.1);
                                callout.Anchor = new Point(0, 0, 0);
                                m_Callout = callout;
                            }
                            var row1 = m_Callout.AddRow();
                            row1.Name = "First Row";
                            row1.Value = "Value1";
                            row1.IsReadOnly = false;
                            row1.ValueChanged += Row1ValueChanged;
                            var row2 = m_Callout.AddRow();
                            row2.Name = "Second Row";
                            row2.Value = "Value2";
                            row2.IsReadOnly = true;
                            m_Callout.Background = SystemColor_e.SelectedItem3;
                            m_Callout.Foreground = SystemColor_e.SelectedItem1;
                            m_Callout.Commit();
                        }
                        else 
                        {
                            m_Callout.Visible = false;
                            m_Callout.Dispose();
                            m_Callout = null;
                        }
                        break;

                    case Commands_e.CreateTriad:
                        if (m_Triad == null)
                        {
                            m_Triad = ((IXDocument3D)Application.Documents.Active).Graphics.PreCreateTriad();
                            var y = new Vector(1, 1, 1);
                            var x = y.CreateAnyPerpendicular();
                            var z = y.Cross(x);
                            m_Triad.Transform = TransformMatrix.Compose(x, y, z, new Point(0.1, 0.1, 0.1));
                            m_Triad.Commit();
                        }
                        else 
                        {
                            m_Triad.Visible = false;
                            m_Triad.Dispose();
                            m_Triad = null;
                        }
                        break;

                    case Commands_e.CreateDragArrow:
                        if (m_DragArrow == null)
                        {
                            m_DragArrow = ((IXDocument3D)Application.Documents.Active).Graphics.PreCreateDragArrow();
                            m_DragArrow.Origin = new Point(0, 0, 0);
                            m_DragArrow.Length = 0.1;
                            m_DragArrow.Direction = new Vector(1, 0, 0);
                            m_DragArrow.CanFlip = true;
                            m_DragArrow.Flipped += OnDragArrowFlipped;
                            m_DragArrow.Selected += OnDragArrowSelected;
                            m_DragArrow.Commit();
                        }
                        else
                        {
                            m_DragArrow.Visible = false;
                            m_DragArrow.Dispose();
                            m_DragArrow = null;
                        }
                        break;

                    case Commands_e.CreateFlatPattern:
                        CreateFlatPattern();
                        break;

                    case Commands_e.CreateDrawing:
                        CreateDrawing();
                        break;

                    case Commands_e.CreateCoordinateSystem:
                        CreateCoordinateSystem();
                        break;

                    case Commands_e.GetPreview:
                        GetPreview();
                        break;

                    case Commands_e.InsertPicture:
                        InsertPicture();
                        break;

                    case Commands_e.HandleAddEvents:
                        HandleAddEvents();
                        break;

                    case Commands_e.ReplaceCompDoc:
                        ReplaceCompDoc();
                        break;

                    case Commands_e.ToggleCustomGraphics:
                        m_CustomGraphicsToggle.Enabled = !m_CustomGraphicsToggle.Enabled;
                        break;

                    case Commands_e.Custom:
                        Custom();
                        break;
                }
            }
            catch 
            {
                Debug.Assert(false);
            }
        }

        private void OnNavigate(PageNavigationAction_e action, Xarial.XCad.UI.PropertyPage.Structures.PageNavigationArg arg)
        {
            arg.Cancel = true;
        }

        private void OnPagePreview(bool enabled, ref bool cancel)
        {
        }

        private void CreateCoordinateSystem()
        {
            var doc = Application.Documents.Active;

            //create (from transforms)
            var coordSysTransf = doc.Features.PreCreateCoordinateSystem();
            coordSysTransf.Transform = TransformMatrix.CreateFromRotation(Math.PI / 2, 0, 0) 
                * TransformMatrix.CreateFromTranslation(new Vector(0.1, 0.2, 0.3));
            coordSysTransf.Commit();

            //create
            CreateCoordinateSystemSketch(doc,
                new Vector(1, 1, 1), new Point(0.1, 0.2, 0.3),
                out var orig, out var lineX, out var lineY, out var lineZ);

            var coordSys = doc.Features.PreCreateCoordinateSystem();
            coordSys.Origin = orig;
            coordSys.AxisX = lineX;
            coordSys.AxisY = lineY;
            coordSys.AxisZ = lineZ;

            coordSys.Commit();

            //edit
            coordSys = doc.Selections.OfType<IXCoordinateSystem>().First();

            CreateCoordinateSystemSketch(doc,
                new Vector(0, 0, 1), new Point(-0.1, -0.2, -0.3),
                out orig, out lineX, out lineY, out lineZ);

            using (coordSys.Edit())
            {
                coordSys.Origin = orig;
                coordSys.AxisX = lineX;
                coordSys.AxisY = lineY;
                coordSys.AxisZ = lineZ;
            }
        }

        private void CreateCoordinateSystemSketch(IXDocument doc,
            Vector dirX, Point orig,
            out IXPoint origPt, out IXLine lineX, out IXLine lineY, out IXLine lineZ)
        {
            var dirY = dirX.CreateAnyPerpendicular();
            var dirZ = dirX.Cross(dirY);

            var sketch = doc.Features.PreCreate3DSketch();

            origPt = sketch.Entities.PreCreatePoint();
            origPt.Coordinate = orig;
            sketch.Entities.Add(origPt);

            lineX = sketch.Entities.PreCreateLine();
            lineX.Geometry = new Line(orig, orig.Move(dirX, 0.1));
            sketch.Entities.Add(lineX);

            lineY = sketch.Entities.PreCreateLine();
            lineY.Geometry = new Line(orig, orig.Move(dirY, 0.1));
            sketch.Entities.Add(lineY);

            lineZ = sketch.Entities.PreCreateLine();
            lineZ.Geometry = new Line(orig, orig.Move(dirZ, 0.1));
            sketch.Entities.Add(lineZ);

            sketch.Commit();
        }

        private void OnCommandStateResolve(Commands_e spec, CommandState state)
        {
            if (spec == Commands_e.ToggleCustomGraphics) 
            {
                state.Checked = m_CustomGraphicsToggle.Enabled;
            }
        }

        private void OnPageKeystrokeHook(IControl ctrl, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            
        }

        private void ReplaceCompDoc()
        {
            var newPath = "";

            var comp = Application.Documents.Active.Selections.OfType<IXComponent>().First();

            comp.MakeIndependent(newPath);
            comp.ReplaceDocument(newPath);

            //var newDoc = Application.Documents.PreCreatePart();
            //newDoc.Path = newPath;

            //comp.ReferencedDocument = newDoc;
        }

        private void Custom()
        {
            var doc = Application.Documents.Active;

            var rollback = doc.Features.RollBack;

            rollback = doc.Features["RB"];

            doc.Features.RollBack = rollback;
        }

        private void HandleAddEvents()
        {
            var doc = Application.Documents.Active;

            switch (doc)
            {
                case IXAssembly assm:
                    assm.ComponentInserted += OnComponentInserted;
                    break;

                case IXDrawing drw:
                    drw.Sheets.SheetCreated += OnSheetCreated;
                    drw.Sheets.Active.DrawingViews.ViewCreated += OnDrawingViewCreated;
                    break;
            }

            doc.Features.FeatureCreated += OnFeatureCreated;
        }

        private void OnDrawingViewCreated(IXDrawing drawing, IXSheet sheet, IXDrawingView view)
        {
        }

        private void OnFeatureCreated(IXDocument sender, IXFeature feature)
        {
        }

        private void OnSheetCreated(IXDrawing sender, IXSheet sheet)
        {
        }

        private void OnComponentInserted(IXAssembly sender, IXComponent component)
        {
        }

        private void InsertPicture()
        {
            var serialize = false;

            var doc = Application.Documents.Active;

            var pict = doc.Selections.OfType<IXSketchPicture>().FirstOrDefault();

            if (pict == null)
            {
                if (serialize)
                {
                    var id = "";
                    var buffer = Convert.FromBase64String(id);

                    using (var stream = new MemoryStream(buffer))
                    {
                        pict = doc.DeserializeObject<ISwSketchPicture>(stream);
                    }
                }
                else
                {
                    var bmp = new System.Drawing.Bitmap(50, 50);
                    
                    using (var graph = System.Drawing.Graphics.FromImage(bmp))
                    {
                        graph.FillRectangle(System.Drawing.Brushes.Red, new System.Drawing.RectangleF(0f, 0f, 50f, 50f));
                    }

                    if (doc is IXDrawing)
                    {
                        pict = ((IXDrawing)doc).Sheets.Last().Sketch.Entities.PreCreate<IXSketchPicture>();
                    }
                    else 
                    {
                        pict = doc.Features.PreCreate<IXSketchPicture>();
                    }

                    pict.Boundary = new Rect2D(0.05, 0.05, new Point(0.1, 0.1, 0));
                    pict.Image = new XDrawingImage(bmp, ImageFormat.Bmp);
                    pict.Commit();

                    var sketch = pict.OwnerSketch;
                }
            }
            else 
            {
                if (serialize)
                {
                    using (var stream = new MemoryStream()) 
                    {
                        pict.Serialize(stream);

                        stream.Seek(0, SeekOrigin.Begin);

                        var id = Convert.ToBase64String(stream.GetBuffer());
                    }
                }
                else 
                {
                    doc.Features.Remove(pict);
                }
            }
        }

        private void GetPreview()
        {
            var inProcess = true;

            if (FileSystemBrowser.BrowseFileSave(out var filePath, "Select file path", FileFilter.BuildFilterString(FileFilter.ImageFiles)))
            {
                if (inProcess)
                {
                    SaveImage(filePath);
                }
                else 
                {
                    var thread = new Thread(() => SaveImage(filePath));
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Start();
                }
            }
        }

        private void SaveImage(string filePath)
        {
            var preview = ((IXDocument3D)Application.Documents.Active).Configurations.Active.Preview;
            var img = preview.ToImage();
            img.Save(filePath);
        }

        private void CreateDrawing()
        {
            var drw = Application.Documents.PreCreateDrawing();
            
            var sheet = drw.Sheets.First();
            sheet.PaperSize = new PaperSize(0.1, 0.1);
            sheet.Scale = new Scale(1, 1);

            var view = sheet.DrawingViews.PreCreate<IXRelativeDrawingView>();
            
            view.Orientation = new RelativeDrawingViewOrientation(
                (IXPlanarFace)Application.Documents.Active.Selections.ElementAt(0), StandardViewType_e.Front,
                (IXPlanarFace)Application.Documents.Active.Selections.ElementAt(1), StandardViewType_e.Bottom);
            
            view.Bodies = new IXBody[] { ((IXPlanarFace)Application.Documents.Active.Selections.First()).Body };

            sheet.DrawingViews.Add(view);

            drw.Commit();
        }

        private void GetBoundingBox()
        {
            var relativeTo = ((ISwDocument3D)Application.Documents.Active).Selections.OfType<IXPlanarRegion>().FirstOrDefault()?.Plane.GetTransformation();

            var bestFit = true;
            var bbox = ((ISwDocument3D)Application.Documents.Active).Evaluation.PreCreateBoundingBox();
            bbox.Scope = Application.Documents.Active.Selections.OfType<IXBody>().ToArray();
            if (!bbox.Scope.Any()) 
            {
                bbox.Scope = null;
            }
            bbox.BestFit = bestFit;
            bbox.RelativeTo = relativeTo;
            bbox.Commit();
            
            var box = bbox.Box;
            
            var bboxSketch = Application.Documents.Active.Features.PreCreate3DSketch();
            
            var centerPt = (IXSketchPoint)bboxSketch.Entities.PreCreatePoint();
            centerPt.Coordinate = box.CenterPoint;
            centerPt.Color = System.Drawing.Color.Yellow;

            var lines = new IXLine[12];

            lines[0] = bboxSketch.Entities.PreCreateLine();
            lines[0].Geometry = new Line(box.GetLeftTopBack(), box.GetLeftTopFront());

            lines[1] = bboxSketch.Entities.PreCreateLine();
            lines[1].Geometry = new Line(box.GetLeftTopFront(), box.GetLeftBottomFront());

            lines[2] = bboxSketch.Entities.PreCreateLine();
            lines[2].Geometry = new Line(box.GetLeftBottomFront(), box.GetLeftBottomBack());

            lines[3] = bboxSketch.Entities.PreCreateLine();
            lines[3].Geometry = new Line(box.GetLeftBottomBack(), box.GetLeftTopBack());

            lines[4] = bboxSketch.Entities.PreCreateLine();
            lines[4].Geometry = new Line(box.GetRightTopBack(), box.GetRightTopFront());

            lines[5] = bboxSketch.Entities.PreCreateLine();
            lines[5].Geometry = new Line(box.GetRightTopFront(), box.GetRightBottomFront());

            lines[6] = bboxSketch.Entities.PreCreateLine();
            lines[6].Geometry = new Line(box.GetRightBottomFront(), box.GetRightBottomBack());

            lines[7] = bboxSketch.Entities.PreCreateLine();
            lines[7].Geometry = new Line(box.GetRightBottomBack(), box.GetRightTopBack());

            lines[8] = bboxSketch.Entities.PreCreateLine();
            lines[8].Geometry = new Line(box.GetLeftTopBack(), box.GetRightTopBack());

            lines[9] = bboxSketch.Entities.PreCreateLine();
            lines[9].Geometry = new Line(box.GetLeftTopFront(), box.GetRightTopFront());

            lines[10] = bboxSketch.Entities.PreCreateLine();
            lines[10].Geometry = new Line(box.GetLeftBottomFront(), box.GetRightBottomFront());

            lines[11] = bboxSketch.Entities.PreCreateLine();
            lines[11].Geometry = new Line(box.GetLeftBottomBack(), box.GetRightBottomBack());

            var axes = new IXSketchLine[3];
            
            axes[0] = (IXSketchLine)bboxSketch.Entities.PreCreateLine();
            axes[0].Geometry = new Line(box.CenterPoint, box.CenterPoint.Move(box.AxisX, 0.1));
            axes[0].Color = System.Drawing.Color.Red;

            axes[1] = (IXSketchLine)bboxSketch.Entities.PreCreateLine();
            axes[1].Geometry = new Line(box.CenterPoint, box.CenterPoint.Move(box.AxisY, 0.1));
            axes[1].Color = System.Drawing.Color.Green;

            axes[2] = (IXSketchLine)bboxSketch.Entities.PreCreateLine();
            axes[2].Geometry = new Line(box.CenterPoint, box.CenterPoint.Move(box.AxisZ, 0.1));
            axes[2].Color = System.Drawing.Color.Blue;

            bboxSketch.Entities.Add(centerPt);
            bboxSketch.Entities.AddRange(lines);
            bboxSketch.Entities.AddRange(axes);

            bboxSketch.Commit();
        }

        private void CreateFlatPattern()
        {
            IXPart part;
            IXPartConfiguration conf;

            if (Application.Documents.Active is IXAssembly)
            {
                var comp = Application.Documents.Active.Selections.OfType<IXPartComponent>().First();
                part = comp.ReferencedDocument;
                conf = comp.ReferencedConfiguration;
            }
            else if (Application.Documents.Active is IXPart)
            {
                part = (IXPart)Application.Documents.Active;
                conf = part.Configurations.Active;
            }
            else 
            {
                throw new NotSupportedException();
            }
                
            var opts = FlatPatternViewOptions_e.BendLines;
            var sheetMetalBody = Application.Documents.Active.Selections.OfType<IXSolidBody>().FirstOrDefault();

            using (var drw = Application.Documents.PreCreateDrawing())
            {
                var sheet = drw.Sheets.First();
                sheet.PaperSize = new PaperSize(0.1, 0.1);
                sheet.Scale = new Scale(1, 1);
                drw.Commit();

                var showBendLines = drw.Options.ViewEntityKindVisibility.BendLines;
                drw.Options.ViewEntityKindVisibility.BendLines = true;

                sheet = drw.Sheets.First();
                var flatPatternView = sheet.DrawingViews.PreCreate<IXFlatPatternDrawingView>();
                flatPatternView.ReferencedDocument = part;
                flatPatternView.ReferencedConfiguration = conf;
                flatPatternView.Scale = new Scale(1, 1);
                flatPatternView.Options = opts;
                flatPatternView.SheetMetalBody = sheetMetalBody;
                sheet.DrawingViews.Add(flatPatternView);
            }
        }

        private void OnDragArrowSelected(IXDragArrow sender)
        {
            sender.Direction *= -1;
        }

        private void OnDragArrowFlipped(IXDragArrow sender, Vector direction)
        {
        }

        private IXTriad m_Triad;
        private IXDragArrow m_DragArrow;

        private bool Row1ValueChanged(IXCalloutBase callout, IXCalloutRow row, string newValue)
            => !string.IsNullOrEmpty(newValue);

        private void OnFeatureManagerTabActivated(IXCustomPanel<WpfUserControl> sender)
        {
        }

        protected override void OnConfigureServices(IXServiceCollection collection)
        {
            collection.Add<IMemoryGeometryBuilderDocumentProvider>(
                () => new LazyNewDocumentGeometryBuilderDocumentProvider(Application), ServiceLifetimeScope_e.Singleton);

            collection.Add<IPropertyPageHandlerProvider, DefaultPropertyPageHandlerProvider>(ServiceLifetimeScope_e.Singleton);
            collection.Add<ICalloutHandlerProvider, DefaultCalloutHandlerProvider>(ServiceLifetimeScope_e.Singleton);
            collection.Add<ITriadHandlerProvider, DefaultTriadHandlerProvider>(ServiceLifetimeScope_e.Singleton);
            collection.Add<IDragArrowHandlerProvider, DefaultDragArrowHandlerProvider>(ServiceLifetimeScope_e.Singleton);
            collection.Add(() => new DynamicTextControlFactory("Hello World Dynamic Text"), ServiceLifetimeScope_e.Singleton);
        }

        private void OnPageDataChanged()
        {
        }

        private void OnNewSelection(IXDocument doc, Xarial.XCad.IXSelObject selObject)
        {
        }

        private void OnClearSelection(IXDocument doc)
        {
        }

        private void OnWindowClosed(Xarial.XCad.UI.IXPopupWindow<WpfWindow> sender)
        {
        }

        private void OnButtonClick(TaskPaneButtons_e spec)
        {
        }
    }
}
