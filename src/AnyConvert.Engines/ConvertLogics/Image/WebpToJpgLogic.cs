using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → JPG.</summary>
public sealed class WebpToJpgLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to JPG";
}
