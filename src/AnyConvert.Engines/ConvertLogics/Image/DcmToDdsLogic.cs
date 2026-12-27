using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → DDS.</summary>
public sealed class DcmToDdsLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to DDS";
}
