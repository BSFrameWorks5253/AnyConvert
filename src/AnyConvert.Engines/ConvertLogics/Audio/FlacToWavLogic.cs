using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → WAV.</summary>
public sealed class FlacToWavLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to WAV";
}
