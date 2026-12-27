using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → PPTX.</summary>
public sealed class PpsxToPptxLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to PPTX";
}
