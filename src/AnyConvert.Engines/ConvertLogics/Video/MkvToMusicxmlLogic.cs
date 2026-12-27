using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MusicXML.</summary>
public sealed class MkvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MusicXML";
}
