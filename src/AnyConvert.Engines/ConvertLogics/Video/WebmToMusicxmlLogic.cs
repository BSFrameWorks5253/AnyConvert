using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MusicXML.</summary>
public sealed class WebmToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MusicXML";
}
