using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → JSON Lines.</summary>
public sealed class NexToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to JSON Lines";
}
