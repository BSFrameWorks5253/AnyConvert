using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → JSON.</summary>
public sealed class TomlToJsonLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to JSON";
}
