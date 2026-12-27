using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → GIMP (XCF).</summary>
public sealed class VtfToXcfLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to GIMP (XCF)";
}
