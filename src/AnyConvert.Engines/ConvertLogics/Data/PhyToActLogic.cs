using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → ACT (Adobe Color Table).</summary>
public sealed class PhyToActLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to ACT (Adobe Color Table)";
}
