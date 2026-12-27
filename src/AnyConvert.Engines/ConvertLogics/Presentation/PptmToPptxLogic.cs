using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → PPTX.</summary>
public sealed class PptmToPptxLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to PPTX";
}
