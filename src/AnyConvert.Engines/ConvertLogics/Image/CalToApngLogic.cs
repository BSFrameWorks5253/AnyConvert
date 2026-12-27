using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → APNG.</summary>
public sealed class CalToApngLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to APNG";
}
