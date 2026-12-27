using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → WBMP.</summary>
public sealed class PcxToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to WBMP";
}
