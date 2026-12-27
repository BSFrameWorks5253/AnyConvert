using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → 3G2.</summary>
public sealed class WebmToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to 3G2";
}
