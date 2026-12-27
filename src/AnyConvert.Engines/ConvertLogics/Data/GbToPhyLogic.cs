using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → PHYLIP.</summary>
public sealed class GbToPhyLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to PHYLIP";
}
