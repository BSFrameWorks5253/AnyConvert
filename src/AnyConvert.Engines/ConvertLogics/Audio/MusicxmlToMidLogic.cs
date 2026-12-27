using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → MIDI.</summary>
public sealed class MusicxmlToMidLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to MIDI";
}
