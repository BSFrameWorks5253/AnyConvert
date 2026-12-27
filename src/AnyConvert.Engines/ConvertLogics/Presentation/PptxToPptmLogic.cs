using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → PPTM.</summary>
public sealed class PptxToPptmLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to PPTM";
}
