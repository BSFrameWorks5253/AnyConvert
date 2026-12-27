using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → AU.</summary>
public sealed class DavToAuLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to AU";
}
