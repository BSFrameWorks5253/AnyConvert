using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → M2TS.</summary>
public sealed class DavToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to M2TS";
}
