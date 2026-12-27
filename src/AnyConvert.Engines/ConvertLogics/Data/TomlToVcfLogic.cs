using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → vCard.</summary>
public sealed class TomlToVcfLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to vCard";
}
