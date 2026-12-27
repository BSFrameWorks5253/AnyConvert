using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → MusicXML.</summary>
public sealed class Aup4ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to MusicXML";
}
