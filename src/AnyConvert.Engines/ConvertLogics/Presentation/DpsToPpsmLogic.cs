using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → PPSM.</summary>
public sealed class DpsToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to PPSM";
}
