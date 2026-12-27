using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → PHYLIP.</summary>
public sealed class GplToPhyLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to PHYLIP";
}
