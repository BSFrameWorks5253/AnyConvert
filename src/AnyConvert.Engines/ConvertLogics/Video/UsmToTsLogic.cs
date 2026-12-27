using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → TS.</summary>
public sealed class UsmToTsLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to TS";
}
