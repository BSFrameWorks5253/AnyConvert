using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → PPM.</summary>
public sealed class TgaToPpmLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to PPM";
}
