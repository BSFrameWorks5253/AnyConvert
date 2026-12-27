using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PSB.</summary>
public sealed class DcmToPsbLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PSB";
}
