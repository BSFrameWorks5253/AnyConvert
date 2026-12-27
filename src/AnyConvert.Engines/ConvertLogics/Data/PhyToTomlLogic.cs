using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → TOML.</summary>
public sealed class PhyToTomlLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to TOML";
}
