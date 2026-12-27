using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → TOML.</summary>
public sealed class JsonlToTomlLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to TOML";
}
