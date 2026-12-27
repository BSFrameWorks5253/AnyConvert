using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PCX.</summary>
public sealed class DcmToPcxLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PCX";
}
