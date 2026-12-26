//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using SolidWorks.Interop.sldworks;
using System;
using System.Linq;
using System.Threading;
using Xarial.XCad.Geometry;
using Xarial.XCad.Geometry.Curves;
using Xarial.XCad.Geometry.Primitives;
using Xarial.XCad.SolidWorks.Geometry.Curves;
using Xarial.XCad.SolidWorks.Geometry.Exceptions;

namespace Xarial.XCad.SolidWorks.Geometry.Primitives
{
    public interface ISwTempLoft : IXLoft, ISwTempPrimitive
    {
        new ISwCurve[] Profiles { get; set; }
        new ISwCurve[] Guides { get; set; }
    }

    public interface ISwTempSurfaceLoft : ISwTempLoft, ISwTempPrimitive
    {
    }

    internal class SwTempSurfaceLoft : SwTempPrimitive, ISwTempSurfaceLoft
    {
        IXCurve[] IXLoft.Profiles
        {
            get => Profiles;
            set => Profiles = value?.Cast<ISwCurve>().ToArray();
        }

        IXCurve[] IXLoft.Guides
        {
            get => Guides;
            set => Guides = value?.Cast<ISwCurve>().ToArray();
        }

        internal SwTempSurfaceLoft(SwTempBody[] bodies, ISwApplication app, bool isCreated)
            : base(bodies, app, isCreated)
        {
        }

        public ISwCurve[] Profiles
        {
            get => m_Creator.CachedProperties.Get<ISwCurve[]>();
            set
            {
                if (IsCommitted)
                {
                    throw new CommitedSegmentReadOnlyParameterException();
                }
                else
                {
                    m_Creator.CachedProperties.Set(value);
                }
            }
        }

        public ISwCurve[] Guides
        {
            get => m_Creator.CachedProperties.Get<ISwCurve[]>();
            set
            {
                if (IsCommitted)
                {
                    throw new CommitedSegmentReadOnlyParameterException();
                }
                else
                {
                    m_Creator.CachedProperties.Set(value);
                }
            }
        }

        protected override ISwTempBody[] CreateBodies(CancellationToken cancellationToken)
        {
            if (Profiles?.Length > 1)
            {
                var matchingFaces = new IFace2[0];

                var surf = (ISurface)m_Modeler.CreateLoftSurface(CreateSplines(Profiles), false, false, CreateSplines(Guides ?? new ISwCurve[0]), 0, 0,
                    null, null, matchingFaces, matchingFaces, false, false, null, null, -1, -1, -1, -1);

                if (surf != null)
                {
                    var surfParams = surf.Parameterization2();
                    var uvRange = new double[] { surfParams.UMin, surfParams.UMax, surfParams.VMin, surfParams.VMax };

                    var body = (IBody2)m_Modeler.CreateSheetFromSurface(surf, uvRange);

                    if (body != null)
                    {
                        return new ISwTempBody[] { m_App.CreateObjectFromDispatch<SwTempBody>(body, null) };
                    }
                    else
                    {
                        throw new Exception("Failed to create loft body");
                    }
                }
                else
                {
                    throw new Exception("Failed to create loft surface. Check that each guide crosses each profile");
                }
            }
            else
            {
                throw new Exception("More than one profile is required");
            }
        }

        private Curve[] CreateSplines(ISwCurve[] curves) => curves.Select(c => GetSingleCurve(c.Curves).MakeBsplineCurve2()).ToArray();
    }
}
