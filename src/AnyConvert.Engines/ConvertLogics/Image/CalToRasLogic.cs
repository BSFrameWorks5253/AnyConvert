using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → Sun Raster.</summary>
public sealed class CalToRasLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to Sun Raster";
}
