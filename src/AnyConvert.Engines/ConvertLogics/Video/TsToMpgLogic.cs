using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MPEG.</summary>
public sealed class TsToMpgLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MPEG";
}
