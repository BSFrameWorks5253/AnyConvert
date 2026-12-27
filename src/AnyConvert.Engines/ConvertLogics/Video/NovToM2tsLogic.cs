using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → M2TS.</summary>
public sealed class NovToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to M2TS";
}
