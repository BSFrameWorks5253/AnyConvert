using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → YUV4MPEG2.</summary>
public sealed class MovToY4mLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to YUV4MPEG2";
}
