using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → AC3.</summary>
public sealed class H265ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to AC3";
}
