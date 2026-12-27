using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → Sun Raster.</summary>
public sealed class HdrToRasLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to Sun Raster";
}
