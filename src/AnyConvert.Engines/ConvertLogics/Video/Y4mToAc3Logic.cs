using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → AC3.</summary>
public sealed class Y4mToAc3Logic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to AC3";
}
