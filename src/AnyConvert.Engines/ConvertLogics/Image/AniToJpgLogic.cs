using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → JPG.</summary>
public sealed class AniToJpgLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to JPG";
}
