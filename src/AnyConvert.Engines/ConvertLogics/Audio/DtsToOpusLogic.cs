using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → OPUS.</summary>
public sealed class DtsToOpusLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to OPUS";
}
