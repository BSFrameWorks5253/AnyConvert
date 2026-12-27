using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → BMP.</summary>
public sealed class XcfToBmpLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to BMP";
}
