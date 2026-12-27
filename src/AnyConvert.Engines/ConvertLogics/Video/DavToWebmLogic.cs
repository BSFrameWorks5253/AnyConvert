using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → WEBM.</summary>
public sealed class DavToWebmLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to WEBM";
}
