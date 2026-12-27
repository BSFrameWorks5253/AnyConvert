using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → YUV4MPEG2.</summary>
public sealed class DvToY4mLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to YUV4MPEG2";
}
