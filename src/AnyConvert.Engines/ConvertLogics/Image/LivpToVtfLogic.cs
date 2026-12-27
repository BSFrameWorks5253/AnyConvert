using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → Valve Texture (VTF).</summary>
public sealed class LivpToVtfLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to Valve Texture (VTF)";
}
