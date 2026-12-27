using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → GIMP (XCF).</summary>
public sealed class JxrToXcfLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to GIMP (XCF)";
}
