using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MP4.</summary>
public sealed class CavsToMp4Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MP4";
}
