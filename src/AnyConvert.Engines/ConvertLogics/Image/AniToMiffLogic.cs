using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → MIFF.</summary>
public sealed class AniToMiffLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to MIFF";
}
