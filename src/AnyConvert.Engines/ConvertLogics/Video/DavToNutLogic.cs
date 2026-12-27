using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → NUT.</summary>
public sealed class DavToNutLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to NUT";
}
