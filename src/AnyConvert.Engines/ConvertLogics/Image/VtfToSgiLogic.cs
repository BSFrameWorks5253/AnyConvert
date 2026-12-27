using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → SGI.</summary>
public sealed class VtfToSgiLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to SGI";
}
