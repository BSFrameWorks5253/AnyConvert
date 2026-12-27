using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → GIF.</summary>
public sealed class RasToGifLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to GIF";
}
