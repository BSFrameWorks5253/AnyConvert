using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → JPG.</summary>
public sealed class TgaToJpgLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to JPG";
}
