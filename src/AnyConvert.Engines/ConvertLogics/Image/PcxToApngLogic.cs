using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → APNG.</summary>
public sealed class PcxToApngLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to APNG";
}
