using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → PPTM.</summary>
public sealed class PotxToPptmLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to PPTM";
}
