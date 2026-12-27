using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → PPTM.</summary>
public sealed class FodpToPptmLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to PPTM";
}
