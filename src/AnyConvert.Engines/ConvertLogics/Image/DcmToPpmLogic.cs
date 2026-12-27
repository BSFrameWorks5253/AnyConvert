using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PPM.</summary>
public sealed class DcmToPpmLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PPM";
}
