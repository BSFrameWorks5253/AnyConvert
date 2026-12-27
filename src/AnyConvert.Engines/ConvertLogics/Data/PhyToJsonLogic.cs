using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → JSON.</summary>
public sealed class PhyToJsonLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to JSON";
}
