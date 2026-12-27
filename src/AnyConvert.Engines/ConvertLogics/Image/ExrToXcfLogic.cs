using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → GIMP (XCF).</summary>
public sealed class ExrToXcfLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to GIMP (XCF)";
}
