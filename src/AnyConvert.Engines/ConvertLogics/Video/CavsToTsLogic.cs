using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → TS.</summary>
public sealed class CavsToTsLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to TS";
}
