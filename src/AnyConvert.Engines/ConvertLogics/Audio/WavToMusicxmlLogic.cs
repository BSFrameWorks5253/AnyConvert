using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → MusicXML.</summary>
public sealed class WavToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to MusicXML";
}
