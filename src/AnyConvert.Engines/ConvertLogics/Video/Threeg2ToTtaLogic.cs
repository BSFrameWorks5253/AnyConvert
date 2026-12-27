using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → TTA.</summary>
public sealed class Threeg2ToTtaLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to TTA";
}
