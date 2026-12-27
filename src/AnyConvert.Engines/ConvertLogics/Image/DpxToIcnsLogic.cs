using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → ICNS.</summary>
public sealed class DpxToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to ICNS";
}
