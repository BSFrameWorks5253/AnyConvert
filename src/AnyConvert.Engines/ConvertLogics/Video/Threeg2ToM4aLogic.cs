using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → M4A.</summary>
public sealed class Threeg2ToM4aLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to M4A";
}
