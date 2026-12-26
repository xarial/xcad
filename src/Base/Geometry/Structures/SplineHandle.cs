//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System.Diagnostics;

namespace Xarial.XCad.Geometry.Structures
{
    /// <summary>
    /// Handle of the spline: point with the optional direction
    /// </summary>
    [DebuggerDisplay("{" + nameof(Position) + "} - {" + nameof(Direction) + "}")]
    public readonly struct SplineHandle
    {
        /// <summary>
        /// Position of the point
        /// </summary>
        public Point Position { get; }

        /// <summary>
        /// Direction of the spline at this point or null if the direction is free
        /// </summary>
        /// <remarks>Directed from the first to the last point of the spline. Length of the vector is not used.
        /// Curvature of the spline can change abruptly at the middle point with the direction</remarks>
        public Vector? Direction { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="position">Position of the point</param>
        /// <param name="direction">Direction of the spline at this point or null if the direction is free</param>
        public SplineHandle(Point position, Vector? direction = null)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// Transforms the position and the direction of this handle
        /// </summary>
        /// <param name="matrix">Transformation matrix</param>
        /// <returns>New transformed handle</returns>
        public SplineHandle Transform(TransformMatrix matrix)
            => new SplineHandle(Position.Transform(matrix), Direction?.Transform(matrix));
    }
}
