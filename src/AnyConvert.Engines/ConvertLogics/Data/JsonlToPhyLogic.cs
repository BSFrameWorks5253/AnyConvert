using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → PHYLIP.</summary>
public sealed class JsonlToPhyLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to PHYLIP";
}
