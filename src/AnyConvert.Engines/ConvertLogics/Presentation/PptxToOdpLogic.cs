using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → ODP.</summary>
public sealed class PptxToOdpLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to ODP";
}
