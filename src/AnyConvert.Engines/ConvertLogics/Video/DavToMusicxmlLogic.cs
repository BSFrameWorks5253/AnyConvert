using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MusicXML.</summary>
public sealed class DavToMusicxmlLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "musicxml";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MusicXML";
}
