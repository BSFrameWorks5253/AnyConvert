using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → E-AC3.</summary>
public sealed class M3u8ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to E-AC3";
}
