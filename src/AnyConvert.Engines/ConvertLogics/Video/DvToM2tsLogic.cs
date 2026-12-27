using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → M2TS.</summary>
public sealed class DvToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to M2TS";
}
