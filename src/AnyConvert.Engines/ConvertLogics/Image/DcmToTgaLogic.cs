using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → TGA.</summary>
public sealed class DcmToTgaLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to TGA";
}
