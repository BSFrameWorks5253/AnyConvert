using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → TTA.</summary>
public sealed class TsToTtaLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to TTA";
}
