using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → M2TS.</summary>
public sealed class OgvToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to M2TS";
}
