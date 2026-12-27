using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → GIF.</summary>
public sealed class BmpToGifLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to GIF";
}
