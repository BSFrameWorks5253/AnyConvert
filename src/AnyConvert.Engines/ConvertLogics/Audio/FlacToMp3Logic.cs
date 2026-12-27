using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → MP3.</summary>
public sealed class FlacToMp3Logic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to MP3";
}
