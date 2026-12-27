using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → M2TS.</summary>
public sealed class CavsToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to M2TS";
}
