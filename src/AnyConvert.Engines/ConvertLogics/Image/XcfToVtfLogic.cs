using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → Valve Texture (VTF).</summary>
public sealed class XcfToVtfLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to Valve Texture (VTF)";
}
