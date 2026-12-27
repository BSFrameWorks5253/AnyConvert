using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → Sun Raster.</summary>
public sealed class OraToRasLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to Sun Raster";
}
