using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → JPG.</summary>
public sealed class AsepriteToJpgLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to JPG";
}
