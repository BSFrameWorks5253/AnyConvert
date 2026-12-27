using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → WEBP.</summary>
public sealed class TgaToWebpLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to WEBP";
}
