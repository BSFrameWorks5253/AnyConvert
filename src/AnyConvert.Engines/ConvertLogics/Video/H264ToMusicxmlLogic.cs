using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → MusicXML.</summary>
public sealed class H264ToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to MusicXML";
}
