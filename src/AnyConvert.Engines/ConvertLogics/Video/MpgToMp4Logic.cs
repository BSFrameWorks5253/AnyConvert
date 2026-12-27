using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MP4.</summary>
public sealed class MpgToMp4Logic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MP4";
}
