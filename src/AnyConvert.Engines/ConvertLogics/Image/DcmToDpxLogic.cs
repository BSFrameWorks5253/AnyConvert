using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → DPX.</summary>
public sealed class DcmToDpxLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to DPX";
}
