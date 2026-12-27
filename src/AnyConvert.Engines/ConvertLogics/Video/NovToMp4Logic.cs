using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MP4.</summary>
public sealed class NovToMp4Logic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MP4";
}
