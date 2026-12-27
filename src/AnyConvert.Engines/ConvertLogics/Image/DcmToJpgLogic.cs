using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → JPG.</summary>
public sealed class DcmToJpgLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to JPG";
}
