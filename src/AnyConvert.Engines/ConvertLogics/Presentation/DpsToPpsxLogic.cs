using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → PPSX.</summary>
public sealed class DpsToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to PPSX";
}
