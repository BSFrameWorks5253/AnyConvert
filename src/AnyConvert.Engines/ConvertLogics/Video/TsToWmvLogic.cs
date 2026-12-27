using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → WMV.</summary>
public sealed class TsToWmvLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to WMV";
}
