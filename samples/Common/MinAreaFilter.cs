using Xarial.XCad;
using Xarial.XCad.Geometry;
using Xarial.XCad.UI.PropertyPage.Base;
using Xarial.XCad.UI.PropertyPage.Services;
using Xarial.XCad.UI.PropertyPage.Structures;

namespace Samples.Common
{
    public class MinAreaFilter : ISelectionCustomFilter
    {
        private const double MIN_AREA = 0.001;

        public void Filter(IControl selBox, IXSelObject selection, SelectionCustomFilterArguments args)
        {
            var area = ((IXFace)selection).Area;

            if (area >= MIN_AREA)
            {
                args.ItemText = $"{((IXFace)selection).Name} ({area * 10000:0} cm²)";
            }
            else
            {
                args.Filter = false;
                args.Reason = "Face is too small";
            }
        }
    }
}
