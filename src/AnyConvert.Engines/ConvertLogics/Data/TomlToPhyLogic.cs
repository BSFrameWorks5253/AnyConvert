using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → PHYLIP.</summary>
public sealed class TomlToPhyLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to PHYLIP";
}
