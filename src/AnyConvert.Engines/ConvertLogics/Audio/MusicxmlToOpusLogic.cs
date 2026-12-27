using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → OPUS.</summary>
public sealed class MusicxmlToOpusLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to OPUS";
}
