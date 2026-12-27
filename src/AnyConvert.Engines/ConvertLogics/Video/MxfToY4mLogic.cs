using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → YUV4MPEG2.</summary>
public sealed class MxfToY4mLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to YUV4MPEG2";
}
