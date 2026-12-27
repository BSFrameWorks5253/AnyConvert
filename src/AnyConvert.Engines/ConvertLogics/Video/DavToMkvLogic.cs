using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MKV.</summary>
public sealed class DavToMkvLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MKV";
}
