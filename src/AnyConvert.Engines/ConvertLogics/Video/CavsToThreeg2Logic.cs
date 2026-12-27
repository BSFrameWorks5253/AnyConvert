using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → 3G2.</summary>
public sealed class CavsToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to 3G2";
}
