using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → 3G2.</summary>
public sealed class NutToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to 3G2";
}
