using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PAM.</summary>
public sealed class DcmToPamLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PAM";
}
