using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → MIFF.</summary>
public sealed class DcmToMiffLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to MIFF";
}
