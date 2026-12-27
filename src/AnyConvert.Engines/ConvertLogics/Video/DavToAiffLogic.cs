using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → AIFF.</summary>
public sealed class DavToAiffLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to AIFF";
}
