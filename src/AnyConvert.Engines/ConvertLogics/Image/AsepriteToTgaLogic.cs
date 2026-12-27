using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → TGA.</summary>
public sealed class AsepriteToTgaLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to TGA";
}
