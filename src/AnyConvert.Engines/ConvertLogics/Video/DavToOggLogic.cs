using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → OGG.</summary>
public sealed class DavToOggLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to OGG";
}
