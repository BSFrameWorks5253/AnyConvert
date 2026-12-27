using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → YUV4MPEG2.</summary>
public sealed class DavToY4mLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to YUV4MPEG2";
}
