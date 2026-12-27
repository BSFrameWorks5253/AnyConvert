using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → 3G2.</summary>
public sealed class WtvToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to 3G2";
}
