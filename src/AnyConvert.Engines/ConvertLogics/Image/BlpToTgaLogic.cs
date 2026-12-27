using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → TGA.</summary>
public sealed class BlpToTgaLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to TGA";
}
