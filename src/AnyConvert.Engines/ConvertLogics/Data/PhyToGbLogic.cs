using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → GenBank.</summary>
public sealed class PhyToGbLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to GenBank";
}
