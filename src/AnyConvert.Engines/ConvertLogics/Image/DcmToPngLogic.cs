using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PNG.</summary>
public sealed class DcmToPngLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PNG";
}
