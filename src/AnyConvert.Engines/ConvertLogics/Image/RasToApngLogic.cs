using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → APNG.</summary>
public sealed class RasToApngLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to APNG";
}
