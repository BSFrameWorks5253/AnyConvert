using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → HEIC.</summary>
public sealed class AniToHeicLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to HEIC";
}
