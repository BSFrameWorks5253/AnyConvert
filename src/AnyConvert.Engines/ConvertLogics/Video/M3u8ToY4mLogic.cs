using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → YUV4MPEG2.</summary>
public sealed class M3u8ToY4mLogic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to YUV4MPEG2";
}
