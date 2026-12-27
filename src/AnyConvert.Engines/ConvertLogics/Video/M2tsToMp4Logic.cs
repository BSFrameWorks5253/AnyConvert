using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → MP4.</summary>
public sealed class M2tsToMp4Logic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to MP4";
}
