using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → JPG.</summary>
public sealed class BmpToJpgLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to JPG";
}
