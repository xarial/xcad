//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Xarial.XCad.Services;

namespace Xarial.XCad.Toolkit.Services
{
    /// <summary>
    /// Default implementation of the tolerances of the memory geometry builder
    /// </summary>
    public class DefaultMemoryGeometryBuilderToleranceProvider : IMemoryGeometryBuilderToleranceProvider
    {
        /// <inheritdoc/>
        public virtual double Knitting => 1E-16;

        /// <inheritdoc/>
        public virtual double Trimming => 1E-05;

        /// <inheritdoc/>
        public virtual double Numeric => 1E-12;

        /// <inheritdoc/>
        public virtual double Length => 1E-8;

        /// <inheritdoc/>
        public virtual double Angle => 1E-6;

        /// <inheritdoc/>
        public virtual double Direction => 1E-6;

        /// <inheritdoc/>
        public virtual double Intersection => 2E-5;

        /// <inheritdoc/>
        public virtual double Outline => 1E-05;

        /// <inheritdoc/>
        public virtual double MaxEdgeLength => 1.5E-3;
    }
}
