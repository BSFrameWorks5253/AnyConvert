using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → ICNS.</summary>
public sealed class CalToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to ICNS";
}
