using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → APNG.</summary>
public sealed class DcmToApngLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to APNG";
}
