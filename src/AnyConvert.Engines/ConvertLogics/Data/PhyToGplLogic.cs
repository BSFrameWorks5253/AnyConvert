using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → GPL (GIMP palette).</summary>
public sealed class PhyToGplLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to GPL (GIMP palette)";
}
