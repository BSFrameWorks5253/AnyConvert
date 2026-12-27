using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → TGA.</summary>
public sealed class AvifToTgaLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to TGA";
}
