using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → 3GP.</summary>
public sealed class Threeg2ToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to 3GP";
}
