using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → Paint.NET (PDN).</summary>
public sealed class DcmToPdnLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to Paint.NET (PDN)";
}
