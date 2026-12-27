using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → AU.</summary>
public sealed class DtsToAuLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to AU";
}
