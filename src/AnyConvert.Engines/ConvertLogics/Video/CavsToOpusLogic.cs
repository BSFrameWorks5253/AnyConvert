using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → OPUS.</summary>
public sealed class CavsToOpusLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to OPUS";
}
