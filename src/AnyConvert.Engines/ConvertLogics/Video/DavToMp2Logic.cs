using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MP2.</summary>
public sealed class DavToMp2Logic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MP2";
}
