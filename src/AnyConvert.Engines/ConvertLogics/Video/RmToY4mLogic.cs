using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → YUV4MPEG2.</summary>
public sealed class RmToY4mLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to YUV4MPEG2";
}
