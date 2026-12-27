using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → 3G2.</summary>
public sealed class DvToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to 3G2";
}
