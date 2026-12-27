using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → PHYLIP.</summary>
public sealed class PalToPhyLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to PHYLIP";
}
