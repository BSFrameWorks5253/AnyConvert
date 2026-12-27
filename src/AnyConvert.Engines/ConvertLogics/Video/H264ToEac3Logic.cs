using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → E-AC3.</summary>
public sealed class H264ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to E-AC3";
}
