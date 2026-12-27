using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → XBM.</summary>
public sealed class DcmToXbmLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to XBM";
}
