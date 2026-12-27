using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → HEIC.</summary>
public sealed class RasToHeicLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to HEIC";
}
