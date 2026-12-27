using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → OGV.</summary>
public sealed class TsToOgvLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to OGV";
}
