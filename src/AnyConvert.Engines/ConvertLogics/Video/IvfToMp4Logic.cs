using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MP4.</summary>
public sealed class IvfToMp4Logic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MP4";
}
