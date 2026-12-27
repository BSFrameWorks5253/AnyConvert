using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → 3G2.</summary>
public sealed class AviToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to 3G2";
}
