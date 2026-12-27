using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → Sun Raster.</summary>
public sealed class AniToRasLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to Sun Raster";
}
