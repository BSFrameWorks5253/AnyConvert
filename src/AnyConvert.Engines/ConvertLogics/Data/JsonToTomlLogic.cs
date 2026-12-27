using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → TOML.</summary>
public sealed class JsonToTomlLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to TOML";
}
