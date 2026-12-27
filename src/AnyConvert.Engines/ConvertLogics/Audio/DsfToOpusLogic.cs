using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → OPUS.</summary>
public sealed class DsfToOpusLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to OPUS";
}
