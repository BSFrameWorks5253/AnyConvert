using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → QOI.</summary>
public sealed class BmpToQoiLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to QOI";
}
