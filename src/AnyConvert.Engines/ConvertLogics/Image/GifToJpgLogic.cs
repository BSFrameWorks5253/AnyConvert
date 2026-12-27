using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → JPG.</summary>
public sealed class GifToJpgLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to JPG";
}
