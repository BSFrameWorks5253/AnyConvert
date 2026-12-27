using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → WEBP.</summary>
public sealed class AniToWebpLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to WEBP";
}
