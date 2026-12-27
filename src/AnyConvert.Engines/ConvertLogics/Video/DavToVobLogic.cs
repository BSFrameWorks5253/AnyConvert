using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → VOB.</summary>
public sealed class DavToVobLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to VOB";
}
