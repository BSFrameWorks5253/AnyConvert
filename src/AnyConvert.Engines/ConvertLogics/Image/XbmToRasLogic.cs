using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → Sun Raster.</summary>
public sealed class XbmToRasLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to Sun Raster";
}
