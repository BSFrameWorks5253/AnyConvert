using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → PSD.</summary>
public sealed class DcmToPsdLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to PSD";
}
