using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → WAV.</summary>
public sealed class AacToWavLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to WAV";
}
