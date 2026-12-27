using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → M4B.</summary>
public sealed class M3u8ToM4bLogic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to M4B";
}
