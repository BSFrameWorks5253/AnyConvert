using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → WBMP.</summary>
public sealed class CalToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to WBMP";
}
