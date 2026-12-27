using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → TOML.</summary>
public sealed class ActToTomlLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to TOML";
}
