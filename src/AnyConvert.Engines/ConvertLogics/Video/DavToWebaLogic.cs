using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → WEBA.</summary>
public sealed class DavToWebaLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to WEBA";
}
