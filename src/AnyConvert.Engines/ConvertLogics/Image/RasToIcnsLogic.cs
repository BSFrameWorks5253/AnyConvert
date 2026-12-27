using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → ICNS.</summary>
public sealed class RasToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to ICNS";
}
