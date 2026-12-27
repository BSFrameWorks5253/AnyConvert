using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → JPEG XL.</summary>
public sealed class DcmToJxlLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to JPEG XL";
}
