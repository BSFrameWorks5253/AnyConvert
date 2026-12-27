using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → E-AC3.</summary>
public sealed class M2tsToEac3Logic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to E-AC3";
}
