using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → MusicXML.</summary>
public sealed class Mp2ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to MusicXML";
}
