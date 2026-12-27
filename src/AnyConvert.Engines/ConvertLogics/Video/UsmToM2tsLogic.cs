using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → M2TS.</summary>
public sealed class UsmToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to M2TS";
}
