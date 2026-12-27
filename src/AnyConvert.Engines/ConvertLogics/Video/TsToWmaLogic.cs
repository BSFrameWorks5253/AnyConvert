using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → WMA.</summary>
public sealed class TsToWmaLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to WMA";
}
