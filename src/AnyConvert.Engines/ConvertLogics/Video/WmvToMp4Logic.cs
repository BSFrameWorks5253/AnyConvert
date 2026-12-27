using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MP4.</summary>
public sealed class WmvToMp4Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MP4";
}
