using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → Sun Raster.</summary>
public sealed class SgiToRasLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to Sun Raster";
}
