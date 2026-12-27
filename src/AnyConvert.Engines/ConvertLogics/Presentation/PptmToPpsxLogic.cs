using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → PPSX.</summary>
public sealed class PptmToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to PPSX";
}
