using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → ACT (Adobe Color Table).</summary>
public sealed class NexToActLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to ACT (Adobe Color Table)";
}
