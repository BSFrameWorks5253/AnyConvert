using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → MIFF.</summary>
public sealed class RasToMiffLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to MIFF";
}
