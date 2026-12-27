using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MP4.</summary>
public sealed class AviToMp4Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MP4";
}
