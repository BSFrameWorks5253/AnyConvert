using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.264 → 3GP.</summary>
public sealed class H264ToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "h264";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.264 to 3GP";
}
