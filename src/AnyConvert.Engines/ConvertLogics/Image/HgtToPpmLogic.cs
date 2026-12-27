using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → PPM.</summary>
public sealed class HgtToPpmLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to PPM";
}
