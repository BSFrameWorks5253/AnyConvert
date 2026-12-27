using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → AU.</summary>
public sealed class Threeg2ToAuLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to AU";
}
