using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → GIMP (XCF).</summary>
public sealed class PpmToXcfLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to GIMP (XCF)";
}
