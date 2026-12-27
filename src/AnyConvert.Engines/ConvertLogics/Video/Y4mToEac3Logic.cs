using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → E-AC3.</summary>
public sealed class Y4mToEac3Logic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to E-AC3";
}
