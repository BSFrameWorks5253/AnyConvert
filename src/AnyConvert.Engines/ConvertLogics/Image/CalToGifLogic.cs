using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → GIF.</summary>
public sealed class CalToGifLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to GIF";
}
