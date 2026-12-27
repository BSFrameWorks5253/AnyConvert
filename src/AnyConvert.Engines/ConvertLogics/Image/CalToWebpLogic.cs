using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → WEBP.</summary>
public sealed class CalToWebpLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to WEBP";
}
