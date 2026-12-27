using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → TS.</summary>
public sealed class RmToTsLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to TS";
}
