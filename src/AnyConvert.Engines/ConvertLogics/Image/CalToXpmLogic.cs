using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → XPM.</summary>
public sealed class CalToXpmLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to XPM";
}
