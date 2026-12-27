using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → FLV.</summary>
public sealed class DavToFlvLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to FLV";
}
