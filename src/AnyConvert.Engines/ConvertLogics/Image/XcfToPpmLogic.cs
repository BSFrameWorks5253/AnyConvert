using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → PPM.</summary>
public sealed class XcfToPpmLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to PPM";
}
