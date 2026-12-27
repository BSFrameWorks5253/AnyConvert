using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → JPEG XL.</summary>
public sealed class AvifToJxlLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to JPEG XL";
}
