using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → YUV4MPEG2.</summary>
public sealed class OgvToY4mLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to YUV4MPEG2";
}
