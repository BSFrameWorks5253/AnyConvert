using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → YUV4MPEG2.</summary>
public sealed class VobToY4mLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to YUV4MPEG2";
}
