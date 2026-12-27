using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → WBMP.</summary>
public sealed class DcmToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to WBMP";
}
