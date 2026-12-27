using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → MPEG.</summary>
public sealed class H265ToMpgLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to MPEG";
}
