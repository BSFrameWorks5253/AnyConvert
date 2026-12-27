using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → M4R.</summary>
public sealed class H264ToM4rLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to M4R";
}
