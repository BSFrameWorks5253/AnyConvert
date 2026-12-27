using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MP2.</summary>
public sealed class CavsToMp2Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MP2";
}
