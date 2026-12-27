using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → TGA.</summary>
public sealed class PngToTgaLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to TGA";
}
