using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → GenBank.</summary>
public sealed class NexToGbLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to GenBank";
}
