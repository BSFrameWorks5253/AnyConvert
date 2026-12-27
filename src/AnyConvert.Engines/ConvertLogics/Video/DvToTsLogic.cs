using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → TS.</summary>
public sealed class DvToTsLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to TS";
}
