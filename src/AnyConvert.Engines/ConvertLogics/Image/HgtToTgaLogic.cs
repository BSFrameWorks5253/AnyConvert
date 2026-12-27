using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → TGA.</summary>
public sealed class HgtToTgaLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to TGA";
}
