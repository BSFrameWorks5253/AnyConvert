using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → GIF.</summary>
public sealed class PpmToGifLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to GIF";
}
