using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → PNG.</summary>
public sealed class RasToPngLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to PNG";
}
