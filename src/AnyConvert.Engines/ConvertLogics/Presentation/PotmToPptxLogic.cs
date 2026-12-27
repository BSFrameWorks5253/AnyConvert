using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → PPTX.</summary>
public sealed class PotmToPptxLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to PPTX";
}
