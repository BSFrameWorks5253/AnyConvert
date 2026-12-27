using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → 3G2.</summary>
public sealed class M2tsToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to 3G2";
}
