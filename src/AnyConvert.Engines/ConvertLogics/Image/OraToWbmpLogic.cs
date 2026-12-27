using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → WBMP.</summary>
public sealed class OraToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to WBMP";
}
