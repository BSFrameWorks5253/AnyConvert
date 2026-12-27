using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → JPEG XL.</summary>
public sealed class WebpToJxlLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to JPEG XL";
}
