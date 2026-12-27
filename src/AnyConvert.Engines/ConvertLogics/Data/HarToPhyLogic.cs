using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → PHYLIP.</summary>
public sealed class HarToPhyLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to PHYLIP";
}
