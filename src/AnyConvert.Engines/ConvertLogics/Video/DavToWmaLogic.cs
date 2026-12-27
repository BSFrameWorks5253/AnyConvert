using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → WMA.</summary>
public sealed class DavToWmaLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to WMA";
}
