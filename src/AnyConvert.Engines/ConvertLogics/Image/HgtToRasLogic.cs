using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → Sun Raster.</summary>
public sealed class HgtToRasLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to Sun Raster";
}
