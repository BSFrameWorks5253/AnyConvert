using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MP4.</summary>
public sealed class TsToMp4Logic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MP4";
}
