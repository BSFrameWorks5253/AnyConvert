using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → NUT.</summary>
public sealed class M3u8ToNutLogic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to NUT";
}
