using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → M4V.</summary>
public sealed class H265ToM4vLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to M4V";
}
