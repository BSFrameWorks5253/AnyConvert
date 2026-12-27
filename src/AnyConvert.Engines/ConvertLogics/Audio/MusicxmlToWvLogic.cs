using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → WavPack.</summary>
public sealed class MusicxmlToWvLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to WavPack";
}
