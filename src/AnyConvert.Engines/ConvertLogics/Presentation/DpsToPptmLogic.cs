using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → PPTM.</summary>
public sealed class DpsToPptmLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to PPTM";
}
