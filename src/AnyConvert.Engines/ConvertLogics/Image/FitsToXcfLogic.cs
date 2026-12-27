using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → GIMP (XCF).</summary>
public sealed class FitsToXcfLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to GIMP (XCF)";
}
