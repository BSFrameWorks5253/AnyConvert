using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MP4.</summary>
public sealed class WtvToMp4Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MP4";
}
