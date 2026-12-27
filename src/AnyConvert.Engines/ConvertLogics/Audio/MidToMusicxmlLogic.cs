using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → MusicXML.</summary>
public sealed class MidToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to MusicXML";
}
