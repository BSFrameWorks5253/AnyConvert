using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → TS.</summary>
public sealed class DavToTsLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to TS";
}
