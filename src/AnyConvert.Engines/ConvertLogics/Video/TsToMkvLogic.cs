using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MKV.</summary>
public sealed class TsToMkvLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MKV";
}
