using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → PHYLIP.</summary>
public sealed class RisToPhyLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to PHYLIP";
}
