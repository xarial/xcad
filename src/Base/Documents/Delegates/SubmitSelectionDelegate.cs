//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Documents.Structures;

namespace Xarial.XCad.Documents.Delegates
{
    /// <summary>
    /// Delegate for the <see cref="IXSelectionRepository.SubmitSelection"/> event
    /// </summary>
    /// <param name="doc">Document where the object is picked</param>
    /// <param name="selObject">Object picked by the user</param>
    /// <param name="args">Selection arguments</param>
    public delegate void SubmitSelectionDelegate(IXDocument doc, IXSelObject selObject, SubmitSelectionArguments args);
}
