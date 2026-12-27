using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → 3G2.</summary>
public sealed class RmToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to 3G2";
}
