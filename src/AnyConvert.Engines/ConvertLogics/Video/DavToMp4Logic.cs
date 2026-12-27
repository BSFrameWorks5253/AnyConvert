using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MP4.</summary>
public sealed class DavToMp4Logic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MP4";
}
