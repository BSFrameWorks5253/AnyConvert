using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → PHYLIP.</summary>
public sealed class NexToPhyLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to PHYLIP";
}
