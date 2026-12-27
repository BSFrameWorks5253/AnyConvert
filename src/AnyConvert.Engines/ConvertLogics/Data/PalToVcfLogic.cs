using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → vCard.</summary>
public sealed class PalToVcfLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to vCard";
}
