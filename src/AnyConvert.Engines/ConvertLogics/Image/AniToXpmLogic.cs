using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → XPM.</summary>
public sealed class AniToXpmLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to XPM";
}
