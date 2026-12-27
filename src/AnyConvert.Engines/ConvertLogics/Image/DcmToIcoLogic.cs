using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → ICO.</summary>
public sealed class DcmToIcoLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to ICO";
}
