using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → Sun Raster.</summary>
public sealed class IcnsToRasLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to Sun Raster";
}
