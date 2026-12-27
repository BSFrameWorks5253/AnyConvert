using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → MP2.</summary>
public sealed class Threeg2ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to MP2";
}
