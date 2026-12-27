using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → ICNS.</summary>
public sealed class DcmToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to ICNS";
}
