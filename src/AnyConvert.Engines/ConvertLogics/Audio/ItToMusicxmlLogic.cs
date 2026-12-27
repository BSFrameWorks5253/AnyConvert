using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for IT (Impulse Tracker module) → MusicXML.</summary>
public sealed class ItToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "it";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "IT (Impulse Tracker module) to MusicXML";
}
