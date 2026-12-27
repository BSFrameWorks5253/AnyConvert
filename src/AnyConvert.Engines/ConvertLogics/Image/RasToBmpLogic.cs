using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → BMP.</summary>
public sealed class RasToBmpLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to BMP";
}
