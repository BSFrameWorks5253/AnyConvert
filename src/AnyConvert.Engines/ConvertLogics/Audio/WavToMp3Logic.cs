using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → MP3.</summary>
public sealed class WavToMp3Logic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to MP3";
}
