using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → M2TS.</summary>
public sealed class RmToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to M2TS";
}
