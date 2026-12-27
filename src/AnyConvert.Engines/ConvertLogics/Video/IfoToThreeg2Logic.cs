using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → 3G2.</summary>
public sealed class IfoToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to 3G2";
}
