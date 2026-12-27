using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → HEIC.</summary>
public sealed class TgaToHeicLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to HEIC";
}
