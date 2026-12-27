using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → AVIF.</summary>
public sealed class AniToAvifLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to AVIF";
}
