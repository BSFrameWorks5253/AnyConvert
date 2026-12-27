using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → 3G2.</summary>
public sealed class MpgToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to 3G2";
}
