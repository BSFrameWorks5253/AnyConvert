using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → YUV4MPEG2.</summary>
public sealed class MkvToY4mLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to YUV4MPEG2";
}
