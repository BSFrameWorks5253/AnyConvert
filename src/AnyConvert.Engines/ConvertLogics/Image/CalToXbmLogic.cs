using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → XBM.</summary>
public sealed class CalToXbmLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to XBM";
}
