using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → JSON.</summary>
public sealed class NexToJsonLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to JSON";
}
