using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → BMP.</summary>
public sealed class DcmToBmpLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to BMP";
}
