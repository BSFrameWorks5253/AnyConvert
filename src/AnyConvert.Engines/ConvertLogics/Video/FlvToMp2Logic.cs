using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MP2.</summary>
public sealed class FlvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MP2";
}
