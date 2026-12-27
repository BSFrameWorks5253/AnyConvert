using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → AVIF.</summary>
public sealed class PcxToAvifLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to AVIF";
}
