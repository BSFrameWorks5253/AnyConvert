using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → ICNS.</summary>
public sealed class PcxToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to ICNS";
}
