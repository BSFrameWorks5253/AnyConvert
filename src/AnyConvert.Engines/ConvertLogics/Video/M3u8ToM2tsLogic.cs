using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → M2TS.</summary>
public sealed class M3u8ToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to M2TS";
}
