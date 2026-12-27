using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → YUV4MPEG2.</summary>
public sealed class UsmToY4mLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to YUV4MPEG2";
}
