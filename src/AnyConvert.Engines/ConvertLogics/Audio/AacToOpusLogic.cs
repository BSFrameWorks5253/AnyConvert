using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → OPUS.</summary>
public sealed class AacToOpusLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to OPUS";
}
