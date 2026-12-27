using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → 3G2.</summary>
public sealed class OgvToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to 3G2";
}
