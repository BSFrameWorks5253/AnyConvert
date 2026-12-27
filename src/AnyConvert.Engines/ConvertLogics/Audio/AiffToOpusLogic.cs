using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → OPUS.</summary>
public sealed class AiffToOpusLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to OPUS";
}
