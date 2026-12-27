using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → PPTX.</summary>
public sealed class PotxToPptxLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to PPTX";
}
