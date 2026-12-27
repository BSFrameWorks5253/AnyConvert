using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → Sun Raster.</summary>
public sealed class PpmToRasLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to Sun Raster";
}
