using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → PPTM.</summary>
public sealed class PpsxToPptmLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to PPTM";
}
