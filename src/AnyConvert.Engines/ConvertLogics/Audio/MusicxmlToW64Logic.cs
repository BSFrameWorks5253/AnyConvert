using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → W64.</summary>
public sealed class MusicxmlToW64Logic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to W64";
}
