using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → GIMP (XCF).</summary>
public sealed class TiffToXcfLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to GIMP (XCF)";
}
