using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → AVIF.</summary>
public sealed class RasToAvifLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to AVIF";
}
