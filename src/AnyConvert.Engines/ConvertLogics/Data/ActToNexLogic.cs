using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → NEXUS.</summary>
public sealed class ActToNexLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to NEXUS";
}
