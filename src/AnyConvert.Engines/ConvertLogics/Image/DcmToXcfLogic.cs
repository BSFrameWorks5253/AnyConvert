using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → GIMP (XCF).</summary>
public sealed class DcmToXcfLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to GIMP (XCF)";
}
