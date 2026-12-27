using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → Valve Texture (VTF).</summary>
public sealed class DcmToVtfLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to Valve Texture (VTF)";
}
