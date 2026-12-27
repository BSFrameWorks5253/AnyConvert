using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → W64.</summary>
public sealed class DavToW64Logic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to W64";
}
