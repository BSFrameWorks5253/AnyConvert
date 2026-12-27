using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → Valve Texture (VTF).</summary>
public sealed class SgiToVtfLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to Valve Texture (VTF)";
}
