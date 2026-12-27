using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → M2TS.</summary>
public sealed class Threeg2ToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to M2TS";
}
