using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → PHYLIP.</summary>
public sealed class ActToPhyLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to PHYLIP";
}
