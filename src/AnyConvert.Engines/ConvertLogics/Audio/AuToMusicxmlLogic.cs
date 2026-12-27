using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → MusicXML.</summary>
public sealed class AuToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to MusicXML";
}
