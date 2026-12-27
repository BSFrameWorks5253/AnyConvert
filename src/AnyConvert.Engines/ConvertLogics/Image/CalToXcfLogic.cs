using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → GIMP (XCF).</summary>
public sealed class CalToXcfLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to GIMP (XCF)";
}
