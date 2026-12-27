using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → 3G2.</summary>
public sealed class UsmToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to 3G2";
}
