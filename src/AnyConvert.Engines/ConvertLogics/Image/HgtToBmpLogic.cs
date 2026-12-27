using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → BMP.</summary>
public sealed class HgtToBmpLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to BMP";
}
