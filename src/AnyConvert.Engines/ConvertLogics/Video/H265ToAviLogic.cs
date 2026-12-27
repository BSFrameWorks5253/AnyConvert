using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → AVI.</summary>
public sealed class H265ToAviLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to AVI";
}
