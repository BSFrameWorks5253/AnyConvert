using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → WAV.</summary>
public sealed class Mp3ToWavLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to WAV";
}
