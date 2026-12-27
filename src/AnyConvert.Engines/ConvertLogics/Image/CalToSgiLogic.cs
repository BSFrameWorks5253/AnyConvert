using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → SGI.</summary>
public sealed class CalToSgiLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to SGI";
}
