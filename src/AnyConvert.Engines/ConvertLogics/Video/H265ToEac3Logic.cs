using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → E-AC3.</summary>
public sealed class H265ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to E-AC3";
}
