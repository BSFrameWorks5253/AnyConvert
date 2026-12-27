using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MP4.</summary>
public sealed class DvToMp4Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MP4";
}
