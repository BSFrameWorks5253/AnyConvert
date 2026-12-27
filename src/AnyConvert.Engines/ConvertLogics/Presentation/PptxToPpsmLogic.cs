using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → PPSM.</summary>
public sealed class PptxToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to PPSM";
}
