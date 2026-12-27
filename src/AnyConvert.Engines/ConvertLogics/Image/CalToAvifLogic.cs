using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → AVIF.</summary>
public sealed class CalToAvifLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to AVIF";
}
