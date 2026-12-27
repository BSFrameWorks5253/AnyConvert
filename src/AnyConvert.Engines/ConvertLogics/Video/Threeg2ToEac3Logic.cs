using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → E-AC3.</summary>
public sealed class Threeg2ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to E-AC3";
}
