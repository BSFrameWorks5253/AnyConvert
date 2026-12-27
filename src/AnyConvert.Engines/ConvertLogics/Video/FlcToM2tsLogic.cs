using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → M2TS.</summary>
public sealed class FlcToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to M2TS";
}
