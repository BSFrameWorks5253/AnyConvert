using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → WMA.</summary>
public sealed class H265ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to WMA";
}
