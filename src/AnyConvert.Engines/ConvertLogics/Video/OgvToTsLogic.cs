using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → TS.</summary>
public sealed class OgvToTsLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to TS";
}
