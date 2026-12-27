using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → 3G2.</summary>
public sealed class FlvToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to 3G2";
}
