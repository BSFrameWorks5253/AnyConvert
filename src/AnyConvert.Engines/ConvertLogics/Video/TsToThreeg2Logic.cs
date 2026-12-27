using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → 3G2.</summary>
public sealed class TsToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to 3G2";
}
