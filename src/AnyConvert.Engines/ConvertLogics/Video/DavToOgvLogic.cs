using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → OGV.</summary>
public sealed class DavToOgvLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to OGV";
}
