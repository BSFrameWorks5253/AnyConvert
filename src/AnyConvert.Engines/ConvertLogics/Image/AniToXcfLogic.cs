using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → GIMP (XCF).</summary>
public sealed class AniToXcfLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to GIMP (XCF)";
}
