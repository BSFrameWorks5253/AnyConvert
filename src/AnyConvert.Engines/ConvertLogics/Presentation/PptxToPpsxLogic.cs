using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → PPSX.</summary>
public sealed class PptxToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to PPSX";
}
