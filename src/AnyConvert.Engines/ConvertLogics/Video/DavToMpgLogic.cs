using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MPEG.</summary>
public sealed class DavToMpgLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MPEG";
}
