using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → GIF.</summary>
public sealed class DcmToGifLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to GIF";
}
