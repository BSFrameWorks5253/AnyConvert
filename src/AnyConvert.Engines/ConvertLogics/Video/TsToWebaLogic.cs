using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → WEBA.</summary>
public sealed class TsToWebaLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to WEBA";
}
