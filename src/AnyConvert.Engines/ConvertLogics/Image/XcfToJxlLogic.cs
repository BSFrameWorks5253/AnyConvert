using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → JPEG XL.</summary>
public sealed class XcfToJxlLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to JPEG XL";
}
