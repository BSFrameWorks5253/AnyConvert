using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → MusicXML.</summary>
public sealed class AacToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to MusicXML";
}
