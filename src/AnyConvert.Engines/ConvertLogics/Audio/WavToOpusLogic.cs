using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → OPUS.</summary>
public sealed class WavToOpusLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to OPUS";
}
