using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → MusicXML.</summary>
public sealed class AiffToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to MusicXML";
}
