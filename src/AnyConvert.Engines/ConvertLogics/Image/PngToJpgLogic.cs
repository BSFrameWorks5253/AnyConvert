using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → JPG.</summary>
public sealed class PngToJpgLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to JPG";
}
