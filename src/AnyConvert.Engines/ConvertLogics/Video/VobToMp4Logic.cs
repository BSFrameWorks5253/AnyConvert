using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MP4.</summary>
public sealed class VobToMp4Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MP4";
}
