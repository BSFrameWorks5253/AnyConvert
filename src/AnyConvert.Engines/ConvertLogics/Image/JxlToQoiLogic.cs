using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → QOI.</summary>
public sealed class JxlToQoiLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to QOI";
}
