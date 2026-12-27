using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → MusicXML.</summary>
public sealed class OpusToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to MusicXML";
}
