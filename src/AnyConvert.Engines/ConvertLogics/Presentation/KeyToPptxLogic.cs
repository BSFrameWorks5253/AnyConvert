using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → PPTX.</summary>
public sealed class KeyToPptxLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to PPTX";
}
