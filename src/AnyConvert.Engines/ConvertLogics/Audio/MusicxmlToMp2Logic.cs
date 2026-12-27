using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → MP2.</summary>
public sealed class MusicxmlToMp2Logic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to MP2";
}
