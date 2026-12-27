using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → WEBP.</summary>
public sealed class RasToWebpLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to WEBP";
}
