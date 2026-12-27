using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → JPEG 2000.</summary>
public sealed class DcmToJp2Logic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to JPEG 2000";
}
