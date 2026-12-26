//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Collections.Generic;

namespace Xarial.XCad.Documents.Structures
{
    /// <summary>
    /// Arguments passed with the <see cref="IXSelectionRepository.SubmitSelection"/> event
    /// </summary>
    public class SubmitSelectionArguments
    {
        /// <summary>
        /// Objects which can be selected instead of the picked one (e.g. bodies of the picked feature)
        /// </summary>
        public IReadOnlyList<IXSelObject> RelatedObjects { get; }

        /// <summary>
        /// True to not select the object, e.g. if it is refused or handled by the subscriber
        /// </summary>
        public bool Cancel { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="relatedObjects">Objects which can be selected instead of the picked one</param>
        public SubmitSelectionArguments(IReadOnlyList<IXSelObject> relatedObjects)
        {
            RelatedObjects = relatedObjects ?? throw new ArgumentNullException(nameof(relatedObjects));
        }
    }
}
