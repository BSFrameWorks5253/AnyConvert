using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → MNG.</summary>
public sealed class AniToMngLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to MNG";
}
