using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → PCX.</summary>
public sealed class CalToPcxLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to PCX";
}
