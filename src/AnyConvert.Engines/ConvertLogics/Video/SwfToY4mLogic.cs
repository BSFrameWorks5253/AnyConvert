using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → YUV4MPEG2.</summary>
public sealed class SwfToY4mLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to YUV4MPEG2";
}
