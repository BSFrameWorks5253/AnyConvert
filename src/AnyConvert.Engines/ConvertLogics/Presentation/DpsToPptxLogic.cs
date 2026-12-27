using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → PPTX.</summary>
public sealed class DpsToPptxLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to PPTX";
}
