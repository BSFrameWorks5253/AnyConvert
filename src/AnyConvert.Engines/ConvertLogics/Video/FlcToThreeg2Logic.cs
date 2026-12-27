using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → 3G2.</summary>
public sealed class FlcToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to 3G2";
}
