using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → JPEG XL.</summary>
public sealed class BmpToJxlLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to JPEG XL";
}
