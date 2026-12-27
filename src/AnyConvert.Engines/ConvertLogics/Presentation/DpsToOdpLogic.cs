using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → ODP.</summary>
public sealed class DpsToOdpLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to ODP";
}
