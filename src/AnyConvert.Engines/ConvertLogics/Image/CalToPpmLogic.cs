using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → PPM.</summary>
public sealed class CalToPpmLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to PPM";
}
