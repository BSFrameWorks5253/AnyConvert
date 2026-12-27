using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → TS.</summary>
public sealed class M2tsToTsLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to TS";
}
