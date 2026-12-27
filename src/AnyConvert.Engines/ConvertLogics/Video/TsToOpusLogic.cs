using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → OPUS.</summary>
public sealed class TsToOpusLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to OPUS";
}
