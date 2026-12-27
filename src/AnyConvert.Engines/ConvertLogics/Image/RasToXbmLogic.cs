using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → XBM.</summary>
public sealed class RasToXbmLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to XBM";
}
