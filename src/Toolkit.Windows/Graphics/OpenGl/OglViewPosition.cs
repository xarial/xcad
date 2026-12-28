//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

namespace Xarial.XCad.Toolkit.Windows.Graphics.OpenGl
{
    /// <summary>
    /// Position of the point in the view, visible coordinates are from -1 to 1
    /// </summary>
    internal readonly struct OglViewPosition
    {
        internal double X { get; }

        internal double Y { get; }

        internal double Z { get; }

        /// <summary>
        /// Distance factor of the perspective view, 1 in the parallel view
        /// </summary>
        internal double Distance { get; }

        internal OglViewPosition(double x, double y, double z, double distance)
        {
            X = x;
            Y = y;
            Z = z;
            Distance = distance;
        }
    }
}
