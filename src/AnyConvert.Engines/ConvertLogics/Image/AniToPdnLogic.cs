using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → Paint.NET (PDN).</summary>
public sealed class AniToPdnLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to Paint.NET (PDN)";
}
