using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → CUR.</summary>
public sealed class DcmToCurLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to CUR";
}
