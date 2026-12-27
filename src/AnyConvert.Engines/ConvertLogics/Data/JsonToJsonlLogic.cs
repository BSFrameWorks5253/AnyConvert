using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → JSON Lines.</summary>
public sealed class JsonToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to JSON Lines";
}
