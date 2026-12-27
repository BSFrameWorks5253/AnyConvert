using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → TOML.</summary>
public sealed class NexToTomlLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to TOML";
}
