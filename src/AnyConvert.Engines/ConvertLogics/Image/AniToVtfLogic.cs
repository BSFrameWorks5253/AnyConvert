using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → Valve Texture (VTF).</summary>
public sealed class AniToVtfLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to Valve Texture (VTF)";
}
