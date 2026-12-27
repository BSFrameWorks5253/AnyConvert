using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → AAC.</summary>
public sealed class DavToAacLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to AAC";
}
