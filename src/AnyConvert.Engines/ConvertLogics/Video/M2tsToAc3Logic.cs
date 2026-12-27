using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → AC3.</summary>
public sealed class M2tsToAc3Logic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to AC3";
}
