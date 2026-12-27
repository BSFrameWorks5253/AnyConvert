using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → AU.</summary>
public sealed class OgvToAuLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to AU";
}
