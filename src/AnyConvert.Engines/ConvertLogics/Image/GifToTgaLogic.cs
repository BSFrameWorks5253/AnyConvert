using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → TGA.</summary>
public sealed class GifToTgaLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to TGA";
}
