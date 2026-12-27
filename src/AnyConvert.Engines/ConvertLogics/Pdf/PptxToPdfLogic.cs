using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PPTX → PDF.</summary>
public sealed class PptxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PPTX to PDF";
}
