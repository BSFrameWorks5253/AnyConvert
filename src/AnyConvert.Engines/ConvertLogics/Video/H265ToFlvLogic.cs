using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → FLV.</summary>
public sealed class H265ToFlvLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to FLV";
}
