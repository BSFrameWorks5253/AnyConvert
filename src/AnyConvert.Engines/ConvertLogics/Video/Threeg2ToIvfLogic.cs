using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → IVF.</summary>
public sealed class Threeg2ToIvfLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to IVF";
}
