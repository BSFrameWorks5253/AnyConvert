using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → MusicXML.</summary>
public sealed class FlacToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to MusicXML";
}
