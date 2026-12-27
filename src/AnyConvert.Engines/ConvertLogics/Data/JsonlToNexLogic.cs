using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → NEXUS.</summary>
public sealed class JsonlToNexLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to NEXUS";
}
