using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → WMV.</summary>
public sealed class DavToWmvLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to WMV";
}
