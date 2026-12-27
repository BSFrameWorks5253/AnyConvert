using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → GIMP (XCF).</summary>
public sealed class BmpToXcfLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to GIMP (XCF)";
}
