using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → MNG.</summary>
public sealed class DcmToMngLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to MNG";
}
