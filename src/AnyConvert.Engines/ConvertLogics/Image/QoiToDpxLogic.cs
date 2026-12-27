using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → DPX.</summary>
public sealed class QoiToDpxLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to DPX";
}
