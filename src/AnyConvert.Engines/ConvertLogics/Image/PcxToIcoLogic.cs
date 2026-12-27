using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → ICO.</summary>
public sealed class PcxToIcoLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to ICO";
}
