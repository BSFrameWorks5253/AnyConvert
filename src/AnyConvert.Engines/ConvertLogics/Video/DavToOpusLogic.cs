using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → OPUS.</summary>
public sealed class DavToOpusLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to OPUS";
}
