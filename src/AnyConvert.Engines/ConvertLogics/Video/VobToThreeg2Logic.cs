using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → 3G2.</summary>
public sealed class VobToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to 3G2";
}
