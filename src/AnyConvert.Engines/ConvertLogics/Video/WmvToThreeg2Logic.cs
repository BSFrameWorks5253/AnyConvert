using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → 3G2.</summary>
public sealed class WmvToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to 3G2";
}
