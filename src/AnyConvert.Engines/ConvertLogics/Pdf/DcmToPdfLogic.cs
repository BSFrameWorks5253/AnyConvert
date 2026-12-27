using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DICOM → PDF.</summary>
public sealed class DcmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DICOM to PDF";
}
