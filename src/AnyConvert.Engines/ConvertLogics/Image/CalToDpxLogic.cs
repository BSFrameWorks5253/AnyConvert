using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → DPX.</summary>
public sealed class CalToDpxLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to DPX";
}
