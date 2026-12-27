using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → Sun Raster.</summary>
public sealed class XcfToRasLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to Sun Raster";
}
