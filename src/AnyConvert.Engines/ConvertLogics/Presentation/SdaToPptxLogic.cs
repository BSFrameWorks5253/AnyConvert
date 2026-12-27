using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → PPTX.</summary>
public sealed class SdaToPptxLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to PPTX";
}
