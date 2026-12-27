using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → XPM.</summary>
public sealed class RasToXpmLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to XPM";
}
