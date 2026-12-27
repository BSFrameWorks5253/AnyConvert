using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → 3G2.</summary>
public sealed class H265ToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to 3G2";
}
