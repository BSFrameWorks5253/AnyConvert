using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → MIFF.</summary>
public sealed class PcxToMiffLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to MIFF";
}
