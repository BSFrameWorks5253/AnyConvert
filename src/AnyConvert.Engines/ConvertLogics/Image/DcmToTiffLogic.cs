using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → TIFF.</summary>
public sealed class DcmToTiffLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to TIFF";
}
