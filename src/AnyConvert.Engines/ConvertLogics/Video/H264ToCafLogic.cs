using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → CAF.</summary>
public sealed class H264ToCafLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to CAF";
}
