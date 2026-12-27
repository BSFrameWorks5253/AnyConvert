using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → 3G2.</summary>
public sealed class M3u8ToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to 3G2";
}
