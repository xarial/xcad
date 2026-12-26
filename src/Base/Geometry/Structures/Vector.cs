//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using System;
using System.Diagnostics;
using Xarial.XCad.Utils;

namespace Xarial.XCad.Geometry.Structures
{
    /// <summary>
    /// Represents the vector
    /// </summary>
    [DebuggerDisplay("{" + nameof(X) + "};{" + nameof(Y) + "};{" + nameof(Z) + "}")]
    public readonly struct Vector : IEquatable<Vector>
    {
        /// <summary>
        /// Converts the vector to the point with the same coordinates
        /// </summary>
        /// <param name="vec">Vector to convert</param>
        public static implicit operator Point(Vector vec) => new Point(vec.X, vec.Y, vec.Z);

        /// <summary>
        /// Deducts one vector of another
        /// </summary>
        /// <param name="vec1">First vector</param>
        /// <param name="vec2">Second vector</param>
        /// <returns>Vector directed from the first vector to the second vector</returns>
        /// <remarks>Direction is the same as in the operator - of <see cref="Point"/>. Use <see cref="Subtract(Vector)"/> to subtract the second vector from the first one</remarks>
        public static Vector operator -(Vector vec1, Vector vec2)
            => (Point)vec1 - (Point)vec2;

        /// <summary>
        /// Adds 2 vectors
        /// </summary>
        /// <param name="vec1">First vector</param>
        /// <param name="vec2">Second vector</param>
        /// <returns>Sum of the vectors</returns>
        public static Vector operator +(Vector vec1, Vector vec2)
            => vec1.Add(vec2);

        /// <summary>
        ///Scales the vector
        /// </summary>
        /// <param name="vec">Vector to scale</param>
        /// <param name="scale">Scale</param>
        /// <returns>Scaled vector</returns>
        public static Vector operator *(Vector vec, double scale)
            => new Vector(vec).Scale(scale);

        /// <summary>
        /// Reverses the vector
        /// </summary>
        /// <param name="vec">Vector to reverse</param>
        /// <returns>Vector of the same length and the opposite direction</returns>
        public static Vector operator -(Vector vec)
            => new Vector(-vec.X, -vec.Y, -vec.Z);

        /// <summary>
        /// Creates the vector between 2 points
        /// </summary>
        /// <param name="start">Start point</param>
        /// <param name="end">End point</param>
        /// <returns>Vector directed from the start point to the end point</returns>
        public static Vector FromPoints(Point start, Point end)
            => new Vector(end.X - start.X, end.Y - start.Y, end.Z - start.Z);

        /// <summary>
        /// X coordinate
        /// </summary>
        public double X { get; }

        /// <summary>
        /// Y coordinate
        /// </summary>
        public double Y { get; }

        /// <summary>
        /// Z coordinate
        /// </summary>
        public double Z { get; }

        /// <summary>
        /// Creates vector by 3 coordinates
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        /// <param name="z">Z coordinate</param>
        public Vector(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Creates vector by direction
        /// </summary>
        /// <param name="dir">Direction of vector</param>
        /// <exception cref="ArgumentNullException">Thrown when input array is null</exception>
        /// <exception cref="ArgumentException">Thrown when size of the input array doesn't equal to 3</exception>
        public Vector(double[] dir)
        {
            var pt = new Point(dir);

            X = pt.X;
            Y = pt.Y;
            Z = pt.Z;
        }

        /// <summary>
        /// Creates vector by as a copy of another vector
        /// </summary>
        /// <param name="vec">Vector to copy</param>
        public Vector(Vector vec) : this(vec.X, vec.Y, vec.Z)
        {
        }

        /// <inheritdoc cref="Point.ToArray"/>
        public double[] ToArray()
            => new double[] { X, Y, Z };

        /// <inheritdoc cref="Point.IsSame(double, double, double, double)"/>
        public bool IsSame(double x, double y, double z, double tol = Numeric.DEFAULT_NUMERIC_TOLERANCE)
            => Numeric.Compare(X, x, tol) && Numeric.Compare(Y, y, tol) && Numeric.Compare(Z, z, tol);

        /// <inheritdoc cref="Point.IsSame(Point, double)"/>
        public bool IsSame(Point pt, double tol = Numeric.DEFAULT_NUMERIC_TOLERANCE)
            => IsSame(pt.X, pt.Y, pt.Z, tol);

        /// <summary>
        /// Moves the end of the vector along the direction by specified distance
        /// </summary>
        /// <param name="dir">Direction of move</param>
        /// <param name="dist">Distance</param>
        /// <returns>New vector</returns>
        /// <remarks>Direction will be normalized and its length is not considered</remarks>
        public Vector Move(Vector dir, double dist)
            => Move(dir.Normalize().Scale(dist));

        /// <summary>
        /// Moves the end of the vector along another vector
        /// </summary>
        /// <param name="moveVec">Direction and length</param>
        /// <returns>New vector</returns>
        public Vector Move(Vector moveVec) => Add(moveVec);

        /// <summary>
        /// Compares the vectors
        /// </summary>
        /// <param name="vec">Another vector</param>
        /// <param name="normalize">Normalized vectors while comparison</param>
        /// <param name="tol">Comparison tolerance</param>
        /// <returns>True if vectors are the same</returns>
        public bool IsSame(Vector vec, bool normalize = true, double tol = Numeric.DEFAULT_NUMERIC_TOLERANCE)
        {
            if (normalize)
            {
                var thisNorm = this.Normalize();
                var otherNorm = vec.Normalize();

                return thisNorm.IsSame(otherNorm.X, otherNorm.Y, otherNorm.Z, tol)
                    || thisNorm.IsSame(-otherNorm.X, -otherNorm.Y, -otherNorm.Z, tol);
            }
            else
            {
                return IsSame(vec.X, vec.Y, vec.Z, tol);
            }
        }

        /// <summary>
        /// Normalizes the vector
        /// </summary>
        /// <returns>New normalized vector or zero vector if the length of this vector is zero</returns>
        public Vector Normalize()
        {
            var thisLen = GetLength();

            if (thisLen != 0)
            {
                return new Vector(X / thisLen, Y / thisLen, Z / thisLen);
            }
            else
            {
                return new Vector(0, 0, 0);
            }
        }

        /// <summary>
        /// Adds another vector to this vector
        /// </summary>
        /// <param name="vector">Vector to add</param>
        /// <returns>Sum of the vectors</returns>
        public Vector Add(Vector vector)
            => new Vector(X + vector.X, Y + vector.Y, Z + vector.Z);

        /// <summary>
        /// Subtracts another vector from this vector
        /// </summary>
        /// <param name="vector">Vector to subtract</param>
        /// <returns>Difference of the vectors</returns>
        /// <remarks>Direction is opposite to the operator - of <see cref="Point"/>, which subtracts the first operand from the second one</remarks>
        public Vector Subtract(Vector vector)
            => new Vector(X - vector.X, Y - vector.Y, Z - vector.Z);

        /// <summary>
        /// Compares the exact coordinates of the vectors
        /// </summary>
        /// <param name="other">Another vector</param>
        /// <returns>True if all coordinates are equal without the tolerance</returns>
        /// <remarks>Unlike in <see cref="IsSame(Vector, bool, double)"/> vectors of the different length or of the opposite direction are not equal</remarks>
        public bool IsEqual(Vector other) => Equals(other);

        /// <inheritdoc cref="IsEqual(Vector)"/>
        public bool Equals(Vector other) => X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Vector other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Numeric.CombineHashCodes(X, Y, Z);

        /// <summary>
        /// Converts this vector to point
        /// </summary>
        /// <returns>Point with the coordinates of this vector</returns>
        public Point ToPoint() => new Point(X, Y, Z);

        /// <summary>
        /// Scales the vector
        /// </summary>
        /// <param name="scalar">Scalar value</param>
        /// <returns>Scaled vector</returns>
        public Vector Scale(double scalar)
            => new Vector(X * scalar, Y * scalar, Z * scalar);

        /// <summary>
        /// Creates a cross product of this vector with another vector
        /// </summary>
        /// <param name="vector">Another vector</param>
        /// <returns>New cross product vector</returns>
        public Vector Cross(Vector vector)
        {
            var x = Y * vector.Z - vector.Y * Z; ;
            var y = (X * vector.Z - vector.X * Z) * -1;
            var z = X * vector.Y - vector.X * Y;

            return new Vector(x, y, z);
        }

        /// <summary>
        /// Returns the length of this vector
        /// </summary>
        /// <returns>Vector length</returns>
        public double GetLength()
            => Math.Sqrt(X * X + Y * Y + Z * Z);

        /// <summary>
        /// Calculates the dot product between vectors
        /// </summary>
        /// <param name="vector">Other vector</param>
        /// <returns>Scalar dot product</returns>
        public double Dot(Vector vector)
            => X * vector.X + Y * vector.Y + Z * vector.Z;

        /// <summary>
        /// Transforms this vector with the transformation matrix
        /// </summary>
        /// <param name="matrix">Transformation matrix</param>
        /// <returns>Transformed vector</returns>
        public Vector Transform(TransformMatrix matrix)
            => new Vector(
                X * matrix.M11 + Y * matrix.M21 + Z * matrix.M31,
                X * matrix.M12 + Y * matrix.M22 + Z * matrix.M32,
                X * matrix.M13 + Y * matrix.M23 + Z * matrix.M33);

        /// <summary>
        /// Applies the transformation to the vector
        /// </summary>
        /// <param name="vec">Source vector</param>
        /// <param name="matrix">Matrix</param>
        /// <returns>Transformed point</returns>
        public static Vector operator *(Vector vec, TransformMatrix matrix)
            => vec.Transform(matrix);

        /// <summary>
        /// Converts to string
        /// </summary>
        public override string ToString() => $"{X};{Y};{Z}";
    }
}