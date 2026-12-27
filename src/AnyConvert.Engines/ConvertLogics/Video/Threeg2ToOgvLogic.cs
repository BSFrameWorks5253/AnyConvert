using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → OGV.</summary>
public sealed class Threeg2ToOgvLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to OGV";
}
