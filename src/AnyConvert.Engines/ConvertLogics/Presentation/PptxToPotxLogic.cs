using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → POTX.</summary>
public sealed class PptxToPotxLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to POTX";
}
