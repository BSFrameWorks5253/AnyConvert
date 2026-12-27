using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → FLAC.</summary>
public sealed class MusicxmlToFlacLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to FLAC";
}
