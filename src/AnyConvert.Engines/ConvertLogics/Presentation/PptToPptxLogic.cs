using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → PPTX.</summary>
public sealed class PptToPptxLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to PPTX";
}
