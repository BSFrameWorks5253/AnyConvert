using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → Sun Raster.</summary>
public sealed class IlbmToRasLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to Sun Raster";
}
