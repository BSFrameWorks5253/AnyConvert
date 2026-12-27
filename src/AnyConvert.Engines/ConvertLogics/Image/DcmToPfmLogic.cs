using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PFM.</summary>
public sealed class DcmToPfmLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PFM";
}
