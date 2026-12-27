using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → NEXUS.</summary>
public sealed class GbToNexLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to NEXUS";
}
