using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → YUV4MPEG2.</summary>
public sealed class FlcToY4mLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to YUV4MPEG2";
}
