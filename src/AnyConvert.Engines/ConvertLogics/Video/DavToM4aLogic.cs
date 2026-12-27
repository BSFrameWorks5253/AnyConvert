using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → M4A.</summary>
public sealed class DavToM4aLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to M4A";
}
