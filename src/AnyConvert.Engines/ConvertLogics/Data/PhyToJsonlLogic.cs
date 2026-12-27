using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → JSON Lines.</summary>
public sealed class PhyToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to JSON Lines";
}
