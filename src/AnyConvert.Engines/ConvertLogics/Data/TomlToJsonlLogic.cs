using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → JSON Lines.</summary>
public sealed class TomlToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to JSON Lines";
}
