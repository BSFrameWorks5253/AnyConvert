using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MusicXML.</summary>
public sealed class FlvToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MusicXML";
}
