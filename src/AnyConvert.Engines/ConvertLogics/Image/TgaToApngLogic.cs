using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → APNG.</summary>
public sealed class TgaToApngLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to APNG";
}
