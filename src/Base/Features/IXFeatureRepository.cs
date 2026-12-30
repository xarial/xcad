//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using Xarial.XCad.Base;
using Xarial.XCad.Features.CustomFeature;
using Xarial.XCad.Features.Delegates;
using Xarial.XCad.Features.Exceptions;
using Xarial.XCad.Sketch;

namespace Xarial.XCad.Features
{
    /// <summary>
    /// Represents collection of features in the document
    /// </summary>
    public interface IXFeatureRepository : IXRepository<IXFeature>
    {
        /// <summary>
        /// Raised when new feature is created
        /// </summary>
        event FeatureCreatedDelegate FeatureCreated;

        /// <summary>
        /// Collection of sketch block definitions
        /// </summary>
        IXSketchBlockDefinitionRepository SketchBlockDefinitions { get; }

        /// <summary>
        /// First feature after the rollback bar or null if the rollback bar is at the end of the feature tree
        /// </summary>
        /// <remarks>Set the feature to move the rollback bar before this feature. Set null to roll forward to the end</remarks>
        /// <exception cref="FeatureRollBackException"/>
        IXFeature RollBack { get; set; }

        /// <summary>
        /// Text typed in the search box of the feature tree or empty string if all features are displayed
        /// </summary>
        /// <remarks>Only hides the features in the tree, all features are still returned by this repository</remarks>
        string TreeSearchText { get; set; }

        /// <summary>
        /// Starts a custom feature insertion process with built-in editor for the property page
        /// </summary>
        ///<param name="featDefType">Definition of the custom feature</param>
        ///<param name="data">Feature data</param>
        void InsertCustomFeature(Type featDefType, object data);

        /// <summary>
        /// Enables or disables feature tree
        /// </summary>
        /// <param name="enable">True to enable, False to disable</param>
        void Enable(bool enable);
    }
}