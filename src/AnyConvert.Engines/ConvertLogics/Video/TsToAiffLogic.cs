using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → AIFF.</summary>
public sealed class TsToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to AIFF";
}
