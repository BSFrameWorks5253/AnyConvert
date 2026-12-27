using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → POTM.</summary>
public sealed class PptmToPotmLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to POTM";
}
