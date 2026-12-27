using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M3U8 → MXF.</summary>
public sealed class M3u8ToMxfLogic : ConversionPairLogicBase
{
    public override string From => "m3u8";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M3U8 to MXF";
}
