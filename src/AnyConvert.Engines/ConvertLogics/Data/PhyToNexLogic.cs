using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → NEXUS.</summary>
public sealed class PhyToNexLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to NEXUS";
}
