using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → TIFF.</summary>
public sealed class AniToTiffLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to TIFF";
}
