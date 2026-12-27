using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → AC3.</summary>
public sealed class TsToAc3Logic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to AC3";
}
