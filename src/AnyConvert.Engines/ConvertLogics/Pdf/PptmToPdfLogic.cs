using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PPTM → PDF.</summary>
public sealed class PptmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PPTM to PDF";
}
