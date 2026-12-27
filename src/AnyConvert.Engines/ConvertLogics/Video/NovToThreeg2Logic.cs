using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → 3G2.</summary>
public sealed class NovToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to 3G2";
}
