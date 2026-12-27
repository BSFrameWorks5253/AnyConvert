using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → FLV.</summary>
public sealed class TsToFlvLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to FLV";
}
