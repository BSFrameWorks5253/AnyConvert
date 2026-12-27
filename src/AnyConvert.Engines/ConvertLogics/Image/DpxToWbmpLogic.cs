using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → WBMP.</summary>
public sealed class DpxToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to WBMP";
}
