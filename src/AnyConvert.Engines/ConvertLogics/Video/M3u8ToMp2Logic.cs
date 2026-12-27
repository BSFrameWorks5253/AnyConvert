using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → MP2.</summary>
public sealed class M3u8ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to MP2";
}
