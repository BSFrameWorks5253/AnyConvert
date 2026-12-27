using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → Sun Raster.</summary>
public sealed class WbmpToRasLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to Sun Raster";
}
