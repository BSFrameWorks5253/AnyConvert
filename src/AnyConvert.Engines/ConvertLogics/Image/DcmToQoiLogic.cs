using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → QOI.</summary>
public sealed class DcmToQoiLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to QOI";
}
