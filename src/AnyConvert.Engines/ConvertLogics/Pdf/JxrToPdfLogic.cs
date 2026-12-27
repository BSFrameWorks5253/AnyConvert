using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for JPEG XR → PDF.</summary>
public sealed class JxrToPdfLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "JPEG XR to PDF";
}
