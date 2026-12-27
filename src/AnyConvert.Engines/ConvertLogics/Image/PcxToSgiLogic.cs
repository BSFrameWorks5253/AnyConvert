using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → SGI.</summary>
public sealed class PcxToSgiLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to SGI";
}
