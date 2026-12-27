using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MP3.</summary>
public sealed class DavToMp3Logic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MP3";
}
