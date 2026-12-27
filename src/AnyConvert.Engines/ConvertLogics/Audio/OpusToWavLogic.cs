using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → WAV.</summary>
public sealed class OpusToWavLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to WAV";
}
