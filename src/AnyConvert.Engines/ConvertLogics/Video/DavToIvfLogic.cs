using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → IVF.</summary>
public sealed class DavToIvfLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to IVF";
}
