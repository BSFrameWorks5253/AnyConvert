using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → AVIF.</summary>
public sealed class XcfToAvifLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to AVIF";
}
