using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → CAF.</summary>
public sealed class DtsToCafLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to CAF";
}
