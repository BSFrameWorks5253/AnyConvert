using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → PPT.</summary>
public sealed class PptxToPptLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to PPT";
}
