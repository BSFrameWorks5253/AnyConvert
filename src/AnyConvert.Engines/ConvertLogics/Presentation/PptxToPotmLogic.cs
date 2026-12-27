using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → POTM.</summary>
public sealed class PptxToPotmLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to POTM";
}
