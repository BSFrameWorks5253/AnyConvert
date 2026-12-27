using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → MOV.</summary>
public sealed class M3u8ToMovLogic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to MOV";
}
