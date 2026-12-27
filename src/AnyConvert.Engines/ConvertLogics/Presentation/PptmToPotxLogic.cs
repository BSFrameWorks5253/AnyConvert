using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → POTX.</summary>
public sealed class PptmToPotxLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to POTX";
}
