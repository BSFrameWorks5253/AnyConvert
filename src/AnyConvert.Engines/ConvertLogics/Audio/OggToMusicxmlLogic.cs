using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → MusicXML.</summary>
public sealed class OggToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to MusicXML";
}
