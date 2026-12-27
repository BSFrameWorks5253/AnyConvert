using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → GIMP (XCF).</summary>
public sealed class RasToXcfLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to GIMP (XCF)";
}
