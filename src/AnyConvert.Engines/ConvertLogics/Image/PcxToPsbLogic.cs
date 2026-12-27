using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → PSB.</summary>
public sealed class PcxToPsbLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to PSB";
}
