using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → M4B.</summary>
public sealed class DavToM4bLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to M4B";
}
