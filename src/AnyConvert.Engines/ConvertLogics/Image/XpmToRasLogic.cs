using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → Sun Raster.</summary>
public sealed class XpmToRasLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to Sun Raster";
}
