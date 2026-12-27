using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → JSON Lines.</summary>
public sealed class ActToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to JSON Lines";
}
