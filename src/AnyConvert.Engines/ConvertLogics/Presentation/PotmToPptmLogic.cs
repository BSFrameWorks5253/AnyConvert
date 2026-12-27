using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → PPTM.</summary>
public sealed class PotmToPptmLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to PPTM";
}
