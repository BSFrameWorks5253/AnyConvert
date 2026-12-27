using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → JSON.</summary>
public sealed class JsonlToJsonLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to JSON";
}
