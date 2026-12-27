using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → NEXUS.</summary>
public sealed class PalToNexLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to NEXUS";
}
