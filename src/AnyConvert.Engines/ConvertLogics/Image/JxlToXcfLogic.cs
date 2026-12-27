using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → GIMP (XCF).</summary>
public sealed class JxlToXcfLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to GIMP (XCF)";
}
