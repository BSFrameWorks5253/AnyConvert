using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → PPTX.</summary>
public sealed class FodpToPptxLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to PPTX";
}
