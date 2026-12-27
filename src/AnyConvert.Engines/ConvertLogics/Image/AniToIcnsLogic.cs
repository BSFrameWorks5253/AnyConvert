using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → ICNS.</summary>
public sealed class AniToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to ICNS";
}
