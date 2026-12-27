using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → 3G2.</summary>
public sealed class DavToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to 3G2";
}
