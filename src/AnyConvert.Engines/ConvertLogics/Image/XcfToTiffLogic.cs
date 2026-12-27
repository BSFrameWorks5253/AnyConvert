using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → TIFF.</summary>
public sealed class XcfToTiffLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to TIFF";
}
