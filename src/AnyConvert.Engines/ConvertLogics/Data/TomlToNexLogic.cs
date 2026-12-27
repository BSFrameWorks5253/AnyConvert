using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → NEXUS.</summary>
public sealed class TomlToNexLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to NEXUS";
}
