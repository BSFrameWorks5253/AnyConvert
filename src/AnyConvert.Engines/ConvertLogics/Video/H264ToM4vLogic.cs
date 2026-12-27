using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → M4V.</summary>
public sealed class H264ToM4vLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to M4V";
}
