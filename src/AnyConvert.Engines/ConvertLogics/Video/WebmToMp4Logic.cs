using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MP4.</summary>
public sealed class WebmToMp4Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MP4";
}
