using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → PPTX.</summary>
public sealed class OdpToPptxLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to PPTX";
}
