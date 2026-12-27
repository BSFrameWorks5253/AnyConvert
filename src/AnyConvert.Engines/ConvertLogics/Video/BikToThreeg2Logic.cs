using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → 3G2.</summary>
public sealed class BikToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to 3G2";
}
