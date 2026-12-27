using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → MIFF.</summary>
public sealed class CalToMiffLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to MIFF";
}
