using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → 3G2.</summary>
public sealed class ThreegpToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to 3G2";
}
