using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → MP3.</summary>
public sealed class MusicxmlToMp3Logic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to MP3";
}
