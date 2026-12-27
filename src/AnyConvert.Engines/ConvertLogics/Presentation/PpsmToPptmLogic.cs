using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → PPTM.</summary>
public sealed class PpsmToPptmLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to PPTM";
}
