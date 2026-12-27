using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → TOML.</summary>
public sealed class VcfToTomlLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to TOML";
}
