using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → CAF.</summary>
public sealed class DavToCafLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to CAF";
}
