using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → M2TS.</summary>
public sealed class TsToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to M2TS";
}
