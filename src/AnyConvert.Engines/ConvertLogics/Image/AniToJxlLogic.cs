using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → JPEG XL.</summary>
public sealed class AniToJxlLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to JPEG XL";
}
