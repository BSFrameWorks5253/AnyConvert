using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → PPM.</summary>
public sealed class RasToPpmLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to PPM";
}
