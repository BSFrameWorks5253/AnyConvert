using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → PPSM.</summary>
public sealed class PptmToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to PPSM";
}
