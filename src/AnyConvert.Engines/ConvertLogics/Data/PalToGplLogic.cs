using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → GPL (GIMP palette).</summary>
public sealed class PalToGplLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to GPL (GIMP palette)";
}
