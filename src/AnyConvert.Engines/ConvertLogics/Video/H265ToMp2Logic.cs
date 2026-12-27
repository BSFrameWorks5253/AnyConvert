using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → MP2.</summary>
public sealed class H265ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to MP2";
}
