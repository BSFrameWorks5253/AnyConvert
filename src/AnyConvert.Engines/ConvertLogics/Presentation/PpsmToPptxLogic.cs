using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → PPTX.</summary>
public sealed class PpsmToPptxLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to PPTX";
}
