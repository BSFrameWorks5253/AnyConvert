using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → WBMP.</summary>
public sealed class IcnsToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to WBMP";
}
