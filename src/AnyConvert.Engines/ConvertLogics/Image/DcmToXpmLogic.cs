using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → XPM.</summary>
public sealed class DcmToXpmLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to XPM";
}
