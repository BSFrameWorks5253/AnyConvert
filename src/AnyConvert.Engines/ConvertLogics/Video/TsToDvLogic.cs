using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → DV.</summary>
public sealed class TsToDvLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to DV";
}
