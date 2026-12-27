using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → AIFF.</summary>
public sealed class MusicxmlToAiffLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to AIFF";
}
