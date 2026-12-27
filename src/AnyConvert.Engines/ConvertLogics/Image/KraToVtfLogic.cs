using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → Valve Texture (VTF).</summary>
public sealed class KraToVtfLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to Valve Texture (VTF)";
}
