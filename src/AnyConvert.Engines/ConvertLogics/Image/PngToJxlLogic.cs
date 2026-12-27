using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → JPEG XL.</summary>
public sealed class PngToJxlLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to JPEG XL";
}
