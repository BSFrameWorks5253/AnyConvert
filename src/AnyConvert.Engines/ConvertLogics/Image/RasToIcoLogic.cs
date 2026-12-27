using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → ICO.</summary>
public sealed class RasToIcoLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to ICO";
}
