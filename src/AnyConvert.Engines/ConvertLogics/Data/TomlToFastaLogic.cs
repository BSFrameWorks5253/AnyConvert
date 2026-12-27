using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → FASTA.</summary>
public sealed class TomlToFastaLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to FASTA";
}
