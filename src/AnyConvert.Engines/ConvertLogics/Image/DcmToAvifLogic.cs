using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → AVIF.</summary>
public sealed class DcmToAvifLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to AVIF";
}
