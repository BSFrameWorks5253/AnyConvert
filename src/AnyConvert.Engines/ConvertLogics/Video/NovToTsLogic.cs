using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → TS.</summary>
public sealed class NovToTsLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to TS";
}
