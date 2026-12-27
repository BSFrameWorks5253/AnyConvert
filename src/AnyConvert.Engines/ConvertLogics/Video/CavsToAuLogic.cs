using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → AU.</summary>
public sealed class CavsToAuLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to AU";
}
