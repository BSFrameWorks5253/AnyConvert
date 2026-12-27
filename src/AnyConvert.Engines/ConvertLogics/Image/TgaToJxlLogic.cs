using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → JPEG XL.</summary>
public sealed class TgaToJxlLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to JPEG XL";
}
