using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → MusicXML.</summary>
public sealed class WvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to MusicXML";
}
